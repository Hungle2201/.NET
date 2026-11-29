#nullable disable
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace QuanLyThuVien.DAL
{
    /// <summary>
    /// Hàm dùng chung cho các lớp DAL: tạo câu lệnh có tham số, chạy truy vấn,
    /// đọc giá trị có thể NULL. Hai cách chạy:
    ///  - tran == null: tự mở kết nối mới qua DBHelper rồi đóng lại.
    ///  - tran != null: dùng tran.Connection và gán cmd.Transaction = tran (quy ước số 1 trong IDal.cs),
    ///    không tự Commit/Rollback.
    /// </summary>
    internal static class DalUtil
    {
        private static DbCommand TaoLenh(DbConnection conn, DbTransaction tran, string sql, object[] thamSo)
        {
            DbCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = tran;
            if (thamSo != null)
            {
                // thamSo dạng cặp: "@ten", giaTri, "@ten2", giaTri2, ...
                for (int i = 0; i + 1 < thamSo.Length; i += 2)
                {
                    DbParameter p = cmd.CreateParameter();
                    p.ParameterName = (string)thamSo[i];
                    p.Value = thamSo[i + 1] ?? DBNull.Value;
                    cmd.Parameters.Add(p);
                }
            }
            return cmd;
        }

        private static T Chay<T>(DbTransaction tran, string sql, object[] thamSo, Func<DbCommand, T> thucHien)
        {
            if (tran != null)
            {
                using (DbCommand cmd = TaoLenh(tran.Connection, tran, sql, thamSo))
                    return thucHien(cmd);
            }
            using (DbConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                using (DbCommand cmd = TaoLenh(conn, null, sql, thamSo))
                    return thucHien(cmd);
            }
        }

        /// <summary>INSERT/UPDATE/DELETE, trả về số dòng bị ảnh hưởng.</summary>
        public static int ExecuteNonQuery(DbTransaction tran, string sql, params object[] thamSo)
        {
            return Chay(tran, sql, thamSo, cmd => cmd.ExecuteNonQuery());
        }

        /// <summary>Lấy một giá trị (COUNT, OUTPUT INSERTED.Ma...) rồi đổi sang int.</summary>
        public static int ExecuteScalarInt(DbTransaction tran, string sql, params object[] thamSo)
        {
            return Chay(tran, sql, thamSo, cmd =>
            {
                object kq = cmd.ExecuteScalar();
                return kq == null || kq == DBNull.Value ? 0 : Convert.ToInt32(kq);
            });
        }

        /// <summary>Đọc danh sách đối tượng, mỗi dòng đổi bằng hàm doc.</summary>
        public static List<T> Query<T>(DbTransaction tran, string sql, Func<DbDataReader, T> doc, params object[] thamSo)
        {
            return Chay(tran, sql, thamSo, cmd =>
            {
                List<T> ds = new List<T>();
                using (DbDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        ds.Add(doc(r));
                }
                return ds;
            });
        }

        /// <summary>Đọc một đối tượng; không có dòng nào thì trả về null (quy ước số 3).</summary>
        public static T QueryOne<T>(DbTransaction tran, string sql, Func<DbDataReader, T> doc, params object[] thamSo) where T : class
        {
            List<T> ds = Query(tran, sql, doc, thamSo);
            return ds.Count > 0 ? ds[0] : null;
        }

        /// <summary>Đổ kết quả truy vấn vào DataTable để gắn lên DataGridView.</summary>
        public static DataTable QueryTable(string sql, params object[] thamSo)
        {
            return Chay(null, sql, thamSo, cmd =>
            {
                DataTable dt = new DataTable();
                using (DbDataReader r = cmd.ExecuteReader())
                    dt.Load(r);
                return dt;
            });
        }

        // ----- Đọc cột có thể NULL -----
        public static string GetString(DbDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? null : (string)v;
        }

        public static int? GetIntNull(DbDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? (int?)null : Convert.ToInt32(v);
        }

        public static DateTime? GetDateNull(DbDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(v);
        }

        /// <summary>Chuỗi tìm kiếm cho LIKE: thoát các ký tự đặc biệt %, _, [.</summary>
        public static string LikePattern(string keyword)
        {
            string k = (keyword ?? "").Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + k + "%";
        }
    }
}
