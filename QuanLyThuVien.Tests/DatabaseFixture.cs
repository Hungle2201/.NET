using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.Tests
{
    /// <summary>
    /// Reset toàn bộ CSDL trước mỗi test bằng cách chạy lại database_sqlserver.sql.
    /// Script có lệnh GO nên phải tách thành batch rồi chạy lần lượt trên kết nối tới master.
    /// </summary>
    public sealed class DatabaseFixture : IDisposable
    {
        // Dùng để kiểm tra chuỗi kết nối có trỏ tới máy local không
        private static readonly string[] LocalPrefixes =
            { ".", "localhost", "(local)", "(localdb)" };

        public DatabaseFixture()
        {
            KiemTraKetNoiCucBo();
            ResetDatabase();
        }

        public void Dispose() { }

        // ----------------------------------------------------------------
        // Kiểm tra an toàn: chỉ cho phép chạy trên máy local
        // ----------------------------------------------------------------
        public static void KiemTraKetNoiCucBo()
        {
            string cs = DBHelper.ConnectionString;
            var builder = new SqlConnectionStringBuilder(cs);
            string server = (builder.DataSource ?? "").Trim().ToLowerInvariant();

            // Tên máy hiện tại (lowercase)
            string mayHienTai = Dns.GetHostName().ToLowerInvariant();

            bool laCucBo = false;
            foreach (string prefix in LocalPrefixes)
            {
                if (server == prefix || server.StartsWith(prefix + "\\") || server.StartsWith(prefix + ","))
                {
                    laCucBo = true;
                    break;
                }
            }
            // Kiểm tra tên máy hiện tại
            if (!laCucBo &&
                (server == mayHienTai || server.StartsWith(mayHienTai + "\\") || server.StartsWith(mayHienTai + ",")))
            {
                laCucBo = true;
            }

            if (!laCucBo)
            {
                throw new InvalidOperationException(
                    $"RÀO AN TOÀN: Chuỗi kết nối trỏ tới '{builder.DataSource}' – không phải máy local.\n" +
                    $"Từ chối thực hiện DROP/CREATE DATABASE trên server từ xa.\n" +
                    $"Sửa App.config để Server bắt đầu bằng '.', 'localhost', '(local)' hoặc tên máy '{mayHienTai}'.");
            }
        }

        // ----------------------------------------------------------------
        // Reset CSDL: đọc file .sql, tách theo GO, chạy tuần tự trên master
        // ----------------------------------------------------------------
        public static void ResetDatabase()
        {
            string sqlFile = Path.Combine(AppContext.BaseDirectory, "database_sqlserver.sql");
            if (!File.Exists(sqlFile))
                throw new FileNotFoundException($"Không tìm thấy file: {sqlFile}");

            string script = File.ReadAllText(sqlFile, System.Text.Encoding.UTF8);

            // Tách batch theo dòng chỉ chứa GO (không phân biệt hoa thường, có thể có khoảng trắng)
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            // Kết nối tới master để có thể DROP/CREATE database
            var builder = new SqlConnectionStringBuilder(DBHelper.ConnectionString)
            {
                InitialCatalog = "master",
                ConnectTimeout = 30
            };

            using (var conn = new SqlConnection(builder.ConnectionString))
            {
                conn.Open();
                foreach (string batch in batches)
                {
                    string trimmed = batch.Trim();
                    if (string.IsNullOrWhiteSpace(trimmed)) continue;

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = trimmed;
                        cmd.CommandTimeout = 60;
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // Đảm bảo các connection pool cũ không giữ lại kết nối tới DB vừa DROP
            SqlConnection.ClearAllPools();
        }
    }
}
