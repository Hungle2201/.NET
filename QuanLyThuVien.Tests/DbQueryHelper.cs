using System;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.Tests
{
    /// <summary>
    /// Helper truy vấn trực tiếp CSDL để kiểm tra trạng thái sau khi gọi BLL/DAL.
    /// Dùng trong các test để xác nhận dữ liệu được ghi đúng.
    /// </summary>
    internal static class DbHelper
    {
        // ----------------------------------------------------------------
        // Lấy kết nối (đã mở)
        // ----------------------------------------------------------------
        public static SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(DBHelper.ConnectionString);
            conn.Open();
            return conn;
        }

        // ----------------------------------------------------------------
        // Truy vấn scalar (int)
        // ----------------------------------------------------------------
        public static int QueryInt(string sql, params object[] args)
        {
            using var conn = OpenConnection();
            using var cmd = BuildCommand(conn, sql, args);
            object result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        // ----------------------------------------------------------------
        // Truy vấn scalar (DateTime?)
        // ----------------------------------------------------------------
        public static DateTime? QueryDate(string sql, params object[] args)
        {
            using var conn = OpenConnection();
            using var cmd = BuildCommand(conn, sql, args);
            object result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(result);
        }

        // ----------------------------------------------------------------
        // Truy vấn scalar (decimal?)
        // ----------------------------------------------------------------
        public static decimal? QueryDecimal(string sql, params object[] args)
        {
            using var conn = OpenConnection();
            using var cmd = BuildCommand(conn, sql, args);
            object result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? (decimal?)null : Convert.ToDecimal(result);
        }

        // ----------------------------------------------------------------
        // Helpers dùng trong các test case
        // ----------------------------------------------------------------

        /// <summary>SoLuongCon hiện tại của sách MaSach.</summary>
        public static int LaySoLuongCon(int maSach)
            => QueryInt("SELECT SoLuongCon FROM QuyenSach WHERE MaSach = @ma", "@ma", maSach);

        /// <summary>Tổng số phiếu mượn trong CSDL.</summary>
        public static int DemPhieuMuon()
            => QueryInt("SELECT COUNT(*) FROM PhieuMuon");

        /// <summary>Số phiếu mượn của một độc giả.</summary>
        public static int DemPhieuMuonCuaDG(int maDG)
            => QueryInt("SELECT COUNT(*) FROM PhieuMuon WHERE MaDG = @dg", "@dg", maDG);

        /// <summary>Tổng số chi tiết mượn trong CSDL.</summary>
        public static int DemChiTietMuon()
            => QueryInt("SELECT COUNT(*) FROM ChiTietMuon");

        /// <summary>Số dòng Phat trong CSDL.</summary>
        public static int DemPhat()
            => QueryInt("SELECT COUNT(*) FROM Phat");

        /// <summary>Số dòng Phat cho một (MaPM, MaSach).</summary>
        public static int DemPhatCuaChiTiet(int maPM, int maSach)
            => QueryInt("SELECT COUNT(*) FROM Phat WHERE MaPM = @pm AND MaSach = @s",
                        "@pm", maPM, "@s", maSach);

        /// <summary>Số tiền phạt cho một (MaPM, MaSach).</summary>
        public static decimal? LaySoTienPhat(int maPM, int maSach)
            => QueryDecimal("SELECT TOP 1 SoTien FROM Phat WHERE MaPM = @pm AND MaSach = @s ORDER BY MaPhat DESC",
                            "@pm", maPM, "@s", maSach);

        /// <summary>NgayTra của chi tiết mượn (null = chưa trả).</summary>
        public static DateTime? LayNgayTra(int maPM, int maSach)
            => QueryDate("SELECT NgayTra FROM ChiTietMuon WHERE MaPM = @pm AND MaSach = @s",
                         "@pm", maPM, "@s", maSach);

        /// <summary>NgayHenTra của phiếu mượn.</summary>
        public static DateTime? LayNgayHenTra(int maPM)
            => QueryDate("SELECT NgayHenTra FROM PhieuMuon WHERE MaPM = @pm", "@pm", maPM);

        /// <summary>MaPM lớn nhất (phiếu mới nhất).</summary>
        public static int LayMaPMMax()
            => QueryInt("SELECT ISNULL(MAX(MaPM), 0) FROM PhieuMuon");

        /// <summary>Số ngày trễ trong bảng Phat cho (MaPM, MaSach).</summary>
        public static int LaySoNgayTre(int maPM, int maSach)
            => QueryInt("SELECT TOP 1 SoNgayTre FROM Phat WHERE MaPM = @pm AND MaSach = @s ORDER BY MaPhat DESC",
                        "@pm", maPM, "@s", maSach);

        /// <summary>TinhTrang của chi tiết mượn.</summary>
        public static string? LayTinhTrang(int maPM, int maSach)
        {
            using var conn = OpenConnection();
            using var cmd = BuildCommand(conn,
                "SELECT TinhTrang FROM ChiTietMuon WHERE MaPM = @pm AND MaSach = @s",
                new object[] { "@pm", maPM, "@s", maSach });
            object result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? null : result.ToString();
        }

        // ----------------------------------------------------------------
        // Build SqlCommand từ cặp (tên tham số, giá trị)
        // ----------------------------------------------------------------
        private static SqlCommand BuildCommand(SqlConnection conn, string sql, object[] args)
        {
            var cmd = new SqlCommand(sql, conn);
            if (args != null)
            {
                for (int i = 0; i + 1 < args.Length; i += 2)
                {
                    string name = (string)args[i];
                    object val = args[i + 1] ?? DBNull.Value;
                    cmd.Parameters.AddWithValue(name, val);
                }
            }
            return cmd;
        }
    }
}
