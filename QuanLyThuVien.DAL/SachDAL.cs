#nullable disable
using System.Collections.Generic;
using System.Data.Common;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class SachDAL : ISachDAL
    {
        private const string Cot = "MaSach, TenSach, TacGia, NamXB, MaNXB, MaLoai, SoLuong, SoLuongCon";

        private static Sach Doc(DbDataReader r)
        {
            return new Sach
            {
                MaSach = (int)r["MaSach"],
                TenSach = (string)r["TenSach"],
                TacGia = DalUtil.GetString(r, "TacGia"),
                NamXB = DalUtil.GetIntNull(r, "NamXB"),
                MaNXB = DalUtil.GetIntNull(r, "MaNXB"),
                MaLoai = (int)r["MaLoai"],
                SoLuong = (int)r["SoLuong"],
                SoLuongCon = (int)r["SoLuongCon"]
            };
        }

        public Sach GetById(int maSach)
        {
            return DalUtil.QueryOne(null, "SELECT " + Cot + " FROM QuyenSach WHERE MaSach = @ma", Doc,
                "@ma", maSach);
        }

        public List<Sach> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return DalUtil.Query(null, "SELECT " + Cot + " FROM QuyenSach ORDER BY TenSach", Doc);

            return DalUtil.Query(null,
                "SELECT " + Cot + " FROM QuyenSach WHERE TenSach LIKE @k OR TacGia LIKE @k ORDER BY TenSach", Doc,
                "@k", DalUtil.LikePattern(keyword));
        }

        public int Insert(Sach sach)
        {
            return DalUtil.ExecuteScalarInt(null,
                "INSERT INTO QuyenSach (TenSach, TacGia, NamXB, MaNXB, MaLoai, SoLuong, SoLuongCon) " +
                "OUTPUT INSERTED.MaSach VALUES (@ten, @tg, @nam, @nxb, @loai, @sl, @slc)",
                "@ten", sach.TenSach, "@tg", sach.TacGia, "@nam", sach.NamXB, "@nxb", sach.MaNXB,
                "@loai", sach.MaLoai, "@sl", sach.SoLuong, "@slc", sach.SoLuongCon);
        }

        public bool Update(Sach sach)
        {
            return DalUtil.ExecuteNonQuery(null,
                "UPDATE QuyenSach SET TenSach = @ten, TacGia = @tg, NamXB = @nam, MaNXB = @nxb, MaLoai = @loai, " +
                "SoLuong = @sl, SoLuongCon = @slc WHERE MaSach = @ma",
                "@ten", sach.TenSach, "@tg", sach.TacGia, "@nam", sach.NamXB, "@nxb", sach.MaNXB,
                "@loai", sach.MaLoai, "@sl", sach.SoLuong, "@slc", sach.SoLuongCon, "@ma", sach.MaSach) > 0;
        }

        public bool Delete(int maSach)
        {
            return DalUtil.ExecuteNonQuery(null, "DELETE FROM QuyenSach WHERE MaSach = @ma", "@ma", maSach) > 0;
        }

        public int CountLichSuMuon(int maSach)
        {
            return DalUtil.ExecuteScalarInt(null, "SELECT COUNT(*) FROM ChiTietMuon WHERE MaSach = @ma", "@ma", maSach);
        }

        public bool GiamSoLuongCon(int maSach, DbTransaction tran)
        {
            return DalUtil.ExecuteNonQuery(tran,
                "UPDATE QuyenSach SET SoLuongCon = SoLuongCon - 1 WHERE MaSach = @ma AND SoLuongCon > 0",
                "@ma", maSach) > 0;
        }

        public void TangSoLuongCon(int maSach, DbTransaction tran)
        {
            DalUtil.ExecuteNonQuery(tran,
                "UPDATE QuyenSach SET SoLuongCon = SoLuongCon + 1 WHERE MaSach = @ma",
                "@ma", maSach);
        }
    }
}
