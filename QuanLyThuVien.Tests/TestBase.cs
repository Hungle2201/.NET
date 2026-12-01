using QuanLyThuVien.DAL;
using QuanLyThuVien.BLL;

namespace QuanLyThuVien.Tests
{
    /// <summary>
    /// Lớp cơ sở cho tất cả test case: reset CSDL trước mỗi test, cung cấp BLL factory.
    /// Kế thừa không dùng Collection fixture để mỗi test class đều có constructor riêng.
    /// </summary>
    public abstract class TestBase
    {
        protected readonly MuonTraBLL MuonTraBll;
        protected readonly SachBLL SachBll;
        protected readonly DocGiaBLL DocGiaBll;
        protected readonly LoaiSachBLL LoaiSachBll;

        protected TestBase()
        {
            // Rào an toàn trước khi DROP/CREATE
            DatabaseFixture.KiemTraKetNoiCucBo();

            // Reset CSDL về trạng thái mẫu
            DatabaseFixture.ResetDatabase();

            // Tạo các BLL theo cách đã quy định
            LoaiSachBll = new LoaiSachBLL(new LoaiSachDAL());
            SachBll = new SachBLL(new SachDAL(), new LoaiSachDAL());
            DocGiaBll = new DocGiaBLL(new DocGiaDAL());
            MuonTraBll = new MuonTraBLL(new DocGiaDAL(), new SachDAL(), new MuonTraDAL(), new PhatDAL());
        }
    }
}
