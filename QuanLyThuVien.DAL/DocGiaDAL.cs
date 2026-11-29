#nullable disable
using System;
using System.Collections.Generic;
using System.Data.Common;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class DocGiaDAL : IDocGiaDAL
    {
        private const string Cot = "MaDG, TenDG, NgaySinh, DiaChi, Email, GioiTinh, HanThe";

        private static DocGia Doc(DbDataReader r)
        {
            return new DocGia
            {
                MaDG = (int)r["MaDG"],
                TenDG = (string)r["TenDG"],
                NgaySinh = DalUtil.GetDateNull(r, "NgaySinh"),
                DiaChi = DalUtil.GetString(r, "DiaChi"),
                Email = DalUtil.GetString(r, "Email"),
                GioiTinh = DalUtil.GetString(r, "GioiTinh"),
                HanThe = Convert.ToDateTime(r["HanThe"])
            };
        }

        public DocGia GetById(int maDG)
        {
            return DalUtil.QueryOne(null, "SELECT " + Cot + " FROM DocGia WHERE MaDG = @ma", Doc, "@ma", maDG);
        }

        public List<DocGia> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return DalUtil.Query(null, "SELECT " + Cot + " FROM DocGia ORDER BY MaDG", Doc);

            // Gõ số thì tìm luôn theo mã độc giả
            int ma;
            bool laSo = int.TryParse(keyword.Trim(), out ma);
            return DalUtil.Query(null,
                "SELECT " + Cot + " FROM DocGia WHERE TenDG LIKE @k OR Email LIKE @k OR MaDG = @ma ORDER BY MaDG", Doc,
                "@k", DalUtil.LikePattern(keyword), "@ma", laSo ? ma : -1);
        }

        public int Insert(DocGia dg)
        {
            return DalUtil.ExecuteScalarInt(null,
                "INSERT INTO DocGia (TenDG, NgaySinh, DiaChi, Email, GioiTinh, HanThe) " +
                "OUTPUT INSERTED.MaDG VALUES (@ten, @ns, @dc, @email, @gt, @han)",
                "@ten", dg.TenDG, "@ns", dg.NgaySinh, "@dc", dg.DiaChi, "@email", dg.Email,
                "@gt", dg.GioiTinh, "@han", dg.HanThe.Date);
        }

        public bool Update(DocGia dg)
        {
            return DalUtil.ExecuteNonQuery(null,
                "UPDATE DocGia SET TenDG = @ten, NgaySinh = @ns, DiaChi = @dc, Email = @email, " +
                "GioiTinh = @gt, HanThe = @han WHERE MaDG = @ma",
                "@ten", dg.TenDG, "@ns", dg.NgaySinh, "@dc", dg.DiaChi, "@email", dg.Email,
                "@gt", dg.GioiTinh, "@han", dg.HanThe.Date, "@ma", dg.MaDG) > 0;
        }

        public bool Delete(int maDG)
        {
            return DalUtil.ExecuteNonQuery(null, "DELETE FROM DocGia WHERE MaDG = @ma", "@ma", maDG) > 0;
        }

        public int CountPhieuMuon(int maDG)
        {
            return DalUtil.ExecuteScalarInt(null, "SELECT COUNT(*) FROM PhieuMuon WHERE MaDG = @ma", "@ma", maDG);
        }
    }
}
