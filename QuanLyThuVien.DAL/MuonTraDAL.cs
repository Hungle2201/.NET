#nullable disable
using System;
using System.Data;
using System.Data.Common;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class MuonTraDAL : IMuonTraDAL
    {
        public bool CoSachQuaHan(int maDG, DateTime ngay, DbTransaction tran)
        {
            return DalUtil.ExecuteScalarInt(tran,
                "SELECT COUNT(*) FROM ChiTietMuon ct JOIN PhieuMuon p ON p.MaPM = ct.MaPM " +
                "WHERE p.MaDG = @dg AND ct.NgayTra IS NULL AND p.NgayHenTra < @ngay",
                "@dg", maDG, "@ngay", ngay.Date) > 0;
        }

        public int CountSachChuaTra(int maDG, DbTransaction tran)
        {
            return DalUtil.ExecuteScalarInt(tran,
                "SELECT COUNT(*) FROM ChiTietMuon ct JOIN PhieuMuon p ON p.MaPM = ct.MaPM " +
                "WHERE p.MaDG = @dg AND ct.NgayTra IS NULL",
                "@dg", maDG);
        }

        public int InsertPhieu(PhieuMuon pm, DbTransaction tran)
        {
            return DalUtil.ExecuteScalarInt(tran,
                "INSERT INTO PhieuMuon (MaDG, MaNV, NgayMuon, NgayHenTra) " +
                "OUTPUT INSERTED.MaPM VALUES (@dg, @nv, @muon, @hen)",
                "@dg", pm.MaDG, "@nv", pm.MaNV, "@muon", pm.NgayMuon.Date, "@hen", pm.NgayHenTra.Date);
        }

        public void InsertChiTiet(int maPM, int maSach, DbTransaction tran)
        {
            DalUtil.ExecuteNonQuery(tran,
                "INSERT INTO ChiTietMuon (MaPM, MaSach) VALUES (@pm, @s)",
                "@pm", maPM, "@s", maSach);
        }

        public int DanhDauDaTra(int maPM, int maSach, DateTime ngayTra, string tinhTrang, DbTransaction tran)
        {
            return DalUtil.ExecuteNonQuery(tran,
                "UPDATE ChiTietMuon SET NgayTra = @nt, TinhTrang = @tt " +
                "WHERE MaPM = @pm AND MaSach = @s AND NgayTra IS NULL",
                "@nt", ngayTra.Date, "@tt", tinhTrang, "@pm", maPM, "@s", maSach);
        }

        public ThongTinPhat GetThongTinPhat(int maPM, int maSach, DbTransaction tran)
        {
            return DalUtil.QueryOne(tran,
                "SELECT p.NgayHenTra, l.DonGiaPhat " +
                "FROM ChiTietMuon ct " +
                "JOIN PhieuMuon p ON p.MaPM = ct.MaPM " +
                "JOIN QuyenSach s ON s.MaSach = ct.MaSach " +
                "JOIN LoaiSach l ON l.MaLoai = s.MaLoai " +
                "WHERE ct.MaPM = @pm AND ct.MaSach = @s",
                r => new ThongTinPhat
                {
                    NgayHenTra = Convert.ToDateTime(r["NgayHenTra"]),
                    DonGiaPhat = (decimal)r["DonGiaPhat"]
                },
                "@pm", maPM, "@s", maSach);
        }

        public DataTable GetChuaTraTheoDocGia(int maDG)
        {
            return DalUtil.QueryTable(
                "SELECT ct.MaPM, ct.MaSach, s.TenSach, p.NgayMuon, p.NgayHenTra " +
                "FROM ChiTietMuon ct " +
                "JOIN PhieuMuon p ON p.MaPM = ct.MaPM " +
                "JOIN QuyenSach s ON s.MaSach = ct.MaSach " +
                "WHERE p.MaDG = @dg AND ct.NgayTra IS NULL " +
                "ORDER BY p.NgayHenTra, ct.MaPM",
                "@dg", maDG);
        }
    }
}
