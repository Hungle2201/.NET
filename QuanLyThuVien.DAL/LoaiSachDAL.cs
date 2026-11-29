#nullable disable
using System.Collections.Generic;
using System.Data.Common;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class LoaiSachDAL : ILoaiSachDAL
    {
        private const string Cot = "MaLoai, TenLoai, DonGiaPhat";

        private static LoaiSach Doc(DbDataReader r)
        {
            return new LoaiSach
            {
                MaLoai = (int)r["MaLoai"],
                TenLoai = (string)r["TenLoai"],
                DonGiaPhat = (decimal)r["DonGiaPhat"]
            };
        }

        public List<LoaiSach> GetAll()
        {
            return DalUtil.Query(null, "SELECT " + Cot + " FROM LoaiSach ORDER BY TenLoai", Doc);
        }

        public LoaiSach GetById(int maLoai)
        {
            return DalUtil.QueryOne(null, "SELECT " + Cot + " FROM LoaiSach WHERE MaLoai = @ma", Doc,
                "@ma", maLoai);
        }

        public int Insert(LoaiSach loai)
        {
            return DalUtil.ExecuteScalarInt(null,
                "INSERT INTO LoaiSach (TenLoai, DonGiaPhat) OUTPUT INSERTED.MaLoai VALUES (@ten, @gia)",
                "@ten", loai.TenLoai, "@gia", loai.DonGiaPhat);
        }

        public bool Update(LoaiSach loai)
        {
            return DalUtil.ExecuteNonQuery(null,
                "UPDATE LoaiSach SET TenLoai = @ten, DonGiaPhat = @gia WHERE MaLoai = @ma",
                "@ten", loai.TenLoai, "@gia", loai.DonGiaPhat, "@ma", loai.MaLoai) > 0;
        }

        public bool Delete(int maLoai)
        {
            return DalUtil.ExecuteNonQuery(null, "DELETE FROM LoaiSach WHERE MaLoai = @ma", "@ma", maLoai) > 0;
        }

        public int CountSach(int maLoai)
        {
            return DalUtil.ExecuteScalarInt(null, "SELECT COUNT(*) FROM QuyenSach WHERE MaLoai = @ma", "@ma", maLoai);
        }
    }
}
