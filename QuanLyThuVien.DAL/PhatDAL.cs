#nullable disable
using System.Data.Common;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class PhatDAL : IPhatDAL
    {
        public int Insert(Phat phat, DbTransaction tran)
        {
            return DalUtil.ExecuteScalarInt(tran,
                "INSERT INTO Phat (MaPM, MaSach, SoNgayTre, SoTien) " +
                "OUTPUT INSERTED.MaPhat VALUES (@pm, @s, @ngay, @tien)",
                "@pm", phat.MaPM, "@s", phat.MaSach, "@ngay", phat.SoNgayTre, "@tien", phat.SoTien);
        }
    }
}
