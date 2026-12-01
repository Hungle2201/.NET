using System;
using System.Collections.Generic;
using Xunit;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

// Tắt chạy song song toàn bộ assembly này
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace QuanLyThuVien.Tests
{
    // =====================================================================
    // CA KIỂM THỬ MƯỢN SÁCH – TaoPhieuMuon
    // =====================================================================
    public class MuonSachTests : TestBase
    {
        // -----------------------------------------------------------------
        // M01: DG1 mượn [1] → thành công; sách 1 giảm 1; NgayHenTra = hôm nay + 14
        // -----------------------------------------------------------------
        [Fact]
        public void M01_DG1_Muon_Sach1_ThanhCong()
        {
            // Arrange
            int slcTruoc = DbHelper.LaySoLuongCon(1); // = 2
            int pmTruoc = DbHelper.LayMaPMMax();
            DateTime homNay = DateTime.Today;

            // Act
            int maPM = MuonTraBll.TaoPhieuMuon(1, new List<int> { 1 }, 1);

            // Assert – phiếu được tạo
            Assert.True(maPM > pmTruoc, "Phải tạo được phiếu mượn mới");

            // Assert – số lượng còn giảm đúng 1
            int slcSau = DbHelper.LaySoLuongCon(1);
            Assert.Equal(slcTruoc - 1, slcSau);

            // Assert – NgayHenTra = hôm nay + SoNgayMuon (14)
            DateTime? ngayHenTra = DbHelper.LayNgayHenTra(maPM);
            Assert.NotNull(ngayHenTra);
            Assert.Equal(homNay.AddDays(QuyDinh.SoNgayMuon), ngayHenTra!.Value.Date);
        }

        // -----------------------------------------------------------------
        // M02: DG1 mượn [1, 2, 7] → thành công; cả 3 sách giảm 1
        // -----------------------------------------------------------------
        [Fact]
        public void M02_DG1_Muon_3Sach_ThanhCong()
        {
            int slc1 = DbHelper.LaySoLuongCon(1);
            int slc2 = DbHelper.LaySoLuongCon(2);
            int slc7 = DbHelper.LaySoLuongCon(7);

            int maPM = MuonTraBll.TaoPhieuMuon(1, new List<int> { 1, 2, 7 }, 1);

            Assert.True(maPM > 0);
            Assert.Equal(slc1 - 1, DbHelper.LaySoLuongCon(1));
            Assert.Equal(slc2 - 1, DbHelper.LaySoLuongCon(2));
            Assert.Equal(slc7 - 1, DbHelper.LaySoLuongCon(7));
        }

        // -----------------------------------------------------------------
        // M03: Mã độc giả 999 → Lỗi "Độc giả không tồn tại"
        // -----------------------------------------------------------------
        [Fact]
        public void M03_MaDG_KhongTonTai_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(999, new List<int> { 7 }, 1));
            Assert.Contains("không tồn tại", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // M04: DG2 mượn [7] → Lỗi "Thẻ thư viện đã hết hạn"
        // -----------------------------------------------------------------
        [Fact]
        public void M04_DG2_TheHetHan_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(2, new List<int> { 7 }, 1));
            Assert.Contains("hết hạn", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // M05: DG3 mượn [7] → Lỗi "đang có sách quá hạn"
        // -----------------------------------------------------------------
        [Fact]
        public void M05_DG3_DangTreHan_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(3, new List<int> { 7 }, 1));
            Assert.Contains("quá hạn", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // M06: DG1 mượn [4] (hết sách) → Lỗi "đã hết"; không tạo phiếu
        // -----------------------------------------------------------------
        [Fact]
        public void M06_HetSach_KhongTaoPhieu_HoanTac()
        {
            int pmTruoc = DbHelper.LayMaPMMax();
            int ctTruoc = DbHelper.DemChiTietMuon();

            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(1, new List<int> { 4 }, 1));

            Assert.Contains("hết", ex.Message, StringComparison.OrdinalIgnoreCase);

            // Không có phiếu mới
            Assert.Equal(pmTruoc, DbHelper.LayMaPMMax());
            // Không có chi tiết mượn mới
            Assert.Equal(ctTruoc, DbHelper.DemChiTietMuon());
            // SoLuongCon sách 4 vẫn 0
            Assert.Equal(0, DbHelper.LaySoLuongCon(4));
        }

        // -----------------------------------------------------------------
        // M07: DG1 mượn [7, 4] → Lỗi vì sách 4 hết; hoàn tác: sách 7 vẫn 5/5
        // -----------------------------------------------------------------
        [Fact]
        public void M07_MuonHaiSach_MotHet_HoanTacHoanToan()
        {
            int pmTruoc = DbHelper.LayMaPMMax();
            int slc7Truoc = DbHelper.LaySoLuongCon(7); // = 5
            int ctTruoc = DbHelper.DemChiTietMuon();

            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(1, new List<int> { 7, 4 }, 1));

            Assert.Contains("hết", ex.Message, StringComparison.OrdinalIgnoreCase);

            // Không có phiếu mới
            Assert.Equal(pmTruoc, DbHelper.LayMaPMMax());
            // Sách 7 phải hoàn tác về 5/5 (không giảm)
            Assert.Equal(slc7Truoc, DbHelper.LaySoLuongCon(7));
            // Không có chi tiết mượn mới
            Assert.Equal(ctTruoc, DbHelper.DemChiTietMuon());
        }

        // -----------------------------------------------------------------
        // M08: DG4 mượn [7, 1] (4 + 2 = 6 > 5) → Lỗi "Vượt giới hạn"
        // -----------------------------------------------------------------
        [Fact]
        public void M08_DG4_VuotGioiHanMuon_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(4, new List<int> { 7, 1 }, 1));
            Assert.Contains("giới hạn", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // M09: DG4 mượn [7] (4 + 1 = 5) → thành công
        // -----------------------------------------------------------------
        [Fact]
        public void M09_DG4_Muon_DungGioiHan_ThanhCong()
        {
            int slc7 = DbHelper.LaySoLuongCon(7);

            int maPM = MuonTraBll.TaoPhieuMuon(4, new List<int> { 7 }, 1);

            Assert.True(maPM > 0);
            Assert.Equal(slc7 - 1, DbHelper.LaySoLuongCon(7));
        }

        // -----------------------------------------------------------------
        // M10: Danh sách sách rỗng hoặc null → Lỗi "Chưa chọn sách nào"
        // -----------------------------------------------------------------
        [Fact]
        public void M10_DanhSachRong_NemLoi()
        {
            var ex1 = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(1, new List<int>(), 1));
            Assert.Contains("chưa chọn", ex1.Message, StringComparison.OrdinalIgnoreCase);

            var ex2 = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(1, null!, 1));
            Assert.Contains("chưa chọn", ex2.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // M11: DG1 mượn [7, 7] → chỉ mượn 1 cuốn; sách 7 giảm đúng 1
        // -----------------------------------------------------------------
        [Fact]
        public void M11_DG1_MuonTrungMa_ChiGiam1()
        {
            int slc7 = DbHelper.LaySoLuongCon(7);

            int maPM = MuonTraBll.TaoPhieuMuon(1, new List<int> { 7, 7 }, 1);

            Assert.True(maPM > 0);
            // Sách 7 chỉ giảm 1 (không giảm 2)
            Assert.Equal(slc7 - 1, DbHelper.LaySoLuongCon(7));
            // Chỉ có 1 chi tiết mượn cho phiếu này
            int ct = DbHelper.QueryInt(
                "SELECT COUNT(*) FROM ChiTietMuon WHERE MaPM = @pm", "@pm", maPM);
            Assert.Equal(1, ct);
        }

        // -----------------------------------------------------------------
        // M12: DG1 mượn [999] → Lỗi "không tồn tại"; không tạo phiếu
        // -----------------------------------------------------------------
        [Fact]
        public void M12_SachKhongTonTai_KhongTaoPhieu_HoanTac()
        {
            int pmTruoc = DbHelper.LayMaPMMax();
            int ctTruoc = DbHelper.DemChiTietMuon();

            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TaoPhieuMuon(1, new List<int> { 999 }, 1));

            Assert.Contains("không tồn tại", ex.Message, StringComparison.OrdinalIgnoreCase);

            // Không có phiếu mới
            Assert.Equal(pmTruoc, DbHelper.LayMaPMMax());
            // Không có chi tiết mượn mới
            Assert.Equal(ctTruoc, DbHelper.DemChiTietMuon());
        }
    }

    // =====================================================================
    // CA KIỂM THỬ TRẢ SÁCH – TraSach
    // =====================================================================
    public class TraSachTests : TestBase
    {
        // -----------------------------------------------------------------
        // T01: Phiếu 2, sách 2 (còn hạn) → không phạt; sách 2 tăng 1; NgayTra = hôm nay
        // -----------------------------------------------------------------
        [Fact]
        public void T01_TraSachConHan_KhongPhat_TangSoLuong()
        {
            int slcTruoc = DbHelper.LaySoLuongCon(2); // = 2
            DateTime homNay = DateTime.Today;

            Phat? phat = MuonTraBll.TraSach(2, 2, "Bình thường");

            // Không phạt
            Assert.Null(phat);

            // SoLuongCon tăng 1
            Assert.Equal(slcTruoc + 1, DbHelper.LaySoLuongCon(2));

            // NgayTra = hôm nay
            DateTime? ngayTra = DbHelper.LayNgayTra(2, 2);
            Assert.NotNull(ngayTra);
            Assert.Equal(homNay, ngayTra!.Value.Date);
        }

        // -----------------------------------------------------------------
        // T02: Trả lại phiếu 2, sách 2 lần nữa → Lỗi "đã được trả"; SoLuongCon không tăng thêm
        // -----------------------------------------------------------------
        [Fact]
        public void T02_TraLanHai_NemLoi_SoLuongKhongTang()
        {
            // Trả lần 1
            MuonTraBll.TraSach(2, 2, "Bình thường");
            int slcSauLan1 = DbHelper.LaySoLuongCon(2);

            // Trả lần 2 → phải lỗi
            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TraSach(2, 2, "Bình thường"));
            Assert.Contains("đã được trả", ex.Message, StringComparison.OrdinalIgnoreCase);

            // SoLuongCon không tăng thêm
            Assert.Equal(slcSauLan1, DbHelper.LaySoLuongCon(2));
        }

        // -----------------------------------------------------------------
        // T03: Phiếu 1, sách 1 (trễ 16 ngày, Giáo trình) → phạt 32.000đ
        // -----------------------------------------------------------------
        [Fact]
        public void T03_TraTreHan_GiaoTrinh_Phat32000()
        {
            int phatTruoc = DbHelper.DemPhat();

            Phat? phat = MuonTraBll.TraSach(1, 1, "Bình thường");

            Assert.NotNull(phat);
            Assert.Equal(32000m, phat!.SoTien);
            Assert.Equal(16, phat.SoNgayTre);

            // Có dòng trong bảng Phat
            Assert.Equal(phatTruoc + 1, DbHelper.DemPhat());
            decimal? soTienDb = DbHelper.LaySoTienPhat(1, 1);
            Assert.NotNull(soTienDb);
            Assert.Equal(32000m, soTienDb!.Value);
        }

        // -----------------------------------------------------------------
        // T04: Phiếu 1, sách 4 (trễ 16 ngày, Văn học) → phạt 16.000đ
        // -----------------------------------------------------------------
        [Fact]
        public void T04_TraTreHan_VanHoc_Phat16000()
        {
            int phatTruoc = DbHelper.DemPhat();

            Phat? phat = MuonTraBll.TraSach(1, 4, "Bình thường");

            Assert.NotNull(phat);
            Assert.Equal(16000m, phat!.SoTien);
            Assert.Equal(16, phat.SoNgayTre);

            // Có dòng trong bảng Phat
            Assert.Equal(phatTruoc + 1, DbHelper.DemPhat());
            decimal? soTienDb = DbHelper.LaySoTienPhat(1, 4);
            Assert.NotNull(soTienDb);
            Assert.Equal(16000m, soTienDb!.Value);
        }

        // -----------------------------------------------------------------
        // T05: Phiếu 1, sách 2 (không thuộc phiếu 1) → Lỗi "không có trong phiếu mượn"
        // -----------------------------------------------------------------
        [Fact]
        public void T05_SachKhongThuocPhieu_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(
                () => MuonTraBll.TraSach(1, 2, "Bình thường"));
            Assert.Contains("không có trong phiếu", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // T06: Trả hết sách của DG3 (T03 + T04) rồi DG3 mượn [7] → thành công
        // -----------------------------------------------------------------
        [Fact]
        public void T06_DG3_TraHetSachTre_RoiMuonLai_ThanhCong()
        {
            // Trả cả 2 sách đang quá hạn của DG3
            MuonTraBll.TraSach(1, 1, "Bình thường");
            MuonTraBll.TraSach(1, 4, "Bình thường");

            // DG3 không còn bị chặn vì quá hạn → mượn được [7]
            int slc7 = DbHelper.LaySoLuongCon(7);
            int maPM = MuonTraBll.TaoPhieuMuon(3, new List<int> { 7 }, 1);

            Assert.True(maPM > 0);
            Assert.Equal(slc7 - 1, DbHelper.LaySoLuongCon(7));
        }

        // -----------------------------------------------------------------
        // T07: Tình trạng bỏ trống → ghi "Bình thường"
        // -----------------------------------------------------------------
        [Fact]
        public void T07_TinhTrangBoTrong_GhiBinhThuong()
        {
            MuonTraBll.TraSach(2, 2, "");

            string? tinhTrang = DbHelper.LayTinhTrang(2, 2);
            Assert.NotNull(tinhTrang);
            Assert.Equal(QuyDinh.TinhTrangMacDinh, tinhTrang);
        }
    }

    // =====================================================================
    // CA KIỂM THỬ TÍNH PHẠT – TinhTienPhat (hàm thuần, không cần CSDL)
    // =====================================================================
    public class TinhPhatTests
    {
        private static readonly DateTime HenTra = new DateTime(2024, 11, 10);

        // -----------------------------------------------------------------
        // P01: Hẹn 10/11, trả 10/11, đơn giá 2.000 → 0đ, 0 ngày
        // -----------------------------------------------------------------
        [Fact]
        public void P01_TraDungHan_KhongPhat()
        {
            decimal tien = MuonTraBLL.TinhTienPhat(HenTra, HenTra, 2000m, out int soNgay);
            Assert.Equal(0m, tien);
            Assert.Equal(0, soNgay);
        }

        // -----------------------------------------------------------------
        // P02: Hẹn 10/11, trả 09/11 (sớm), đơn giá 2.000 → 0đ, 0 ngày
        // -----------------------------------------------------------------
        [Fact]
        public void P02_TraSom_KhongPhat()
        {
            decimal tien = MuonTraBLL.TinhTienPhat(HenTra, HenTra.AddDays(-1), 2000m, out int soNgay);
            Assert.Equal(0m, tien);
            Assert.Equal(0, soNgay);
        }

        // -----------------------------------------------------------------
        // P03: Hẹn 10/11, trả 11/11, đơn giá 2.000 → 2.000đ, 1 ngày
        // -----------------------------------------------------------------
        [Fact]
        public void P03_TreTre1Ngay_Phat2000()
        {
            decimal tien = MuonTraBLL.TinhTienPhat(HenTra, HenTra.AddDays(1), 2000m, out int soNgay);
            Assert.Equal(2000m, tien);
            Assert.Equal(1, soNgay);
        }

        // -----------------------------------------------------------------
        // P04: Hẹn 10/11, trả 20/11, đơn giá 1.500 → 15.000đ, 10 ngày
        // -----------------------------------------------------------------
        [Fact]
        public void P04_Tre10Ngay_Phat15000()
        {
            decimal tien = MuonTraBLL.TinhTienPhat(HenTra, HenTra.AddDays(10), 1500m, out int soNgay);
            Assert.Equal(15000m, tien);
            Assert.Equal(10, soNgay);
        }
    }

    // =====================================================================
    // CA KIỂM THỬ SÁCH – SachBLL
    // =====================================================================
    public class SachTests : TestBase
    {
        // -----------------------------------------------------------------
        // S01: Thêm sách hợp lệ, SoLuong = 4 → thành công; SoLuongCon = 4
        // -----------------------------------------------------------------
        [Fact]
        public void S01_ThemSachHopLe_ThanhCong_SoLuongConBang4()
        {
            var sach = new Sach
            {
                TenSach = "Giáo trình Test",
                TacGia = "Tác giả A",
                NamXB = 2020,
                MaNXB = 1,
                MaLoai = 1,
                SoLuong = 4
            };

            int maSach = SachBll.Them(sach);
            Assert.True(maSach > 0);

            int slc = DbHelper.LaySoLuongCon(maSach);
            Assert.Equal(4, slc);
        }

        // -----------------------------------------------------------------
        // S02: Tên sách rỗng → Lỗi "Tên sách không được để trống"
        // -----------------------------------------------------------------
        [Fact]
        public void S02_TenRong_NemLoi()
        {
            var sach = new Sach { TenSach = "", MaLoai = 1, SoLuong = 1 };
            var ex = Assert.Throws<BusinessException>(() => SachBll.Them(sach));
            Assert.Contains("tên sách", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // S03: SoLuong = -1 → Lỗi "Số lượng không được âm"
        // -----------------------------------------------------------------
        [Fact]
        public void S03_SoLuongAm_NemLoi()
        {
            var sach = new Sach { TenSach = "Test", MaLoai = 1, SoLuong = -1 };
            var ex = Assert.Throws<BusinessException>(() => SachBll.Them(sach));
            Assert.Contains("số lượng", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // S04: Loại sách 999 → Lỗi "Loại sách không tồn tại"
        // -----------------------------------------------------------------
        [Fact]
        public void S04_LoaiSachKhongTonTai_NemLoi()
        {
            var sach = new Sach { TenSach = "Test", MaLoai = 999, SoLuong = 1 };
            var ex = Assert.Throws<BusinessException>(() => SachBll.Them(sach));
            Assert.Contains("loại sách", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // S05: Sửa sách 1 (đang mượn 1) thành SoLuong = 1 → thành công; SoLuongCon = 0
        // -----------------------------------------------------------------
        [Fact]
        public void S05_SuaSoLuong_KhongViPham_ThanhCong()
        {
            // Sách 1: SoLuong=3, SoLuongCon=2, đang mượn 1
            var sach = new Sach
            {
                MaSach = 1,
                TenSach = "Lập trình C# căn bản",
                TacGia = "Nhiều tác giả",
                NamXB = 2020,
                MaNXB = 1,
                MaLoai = 1,
                SoLuong = 1  // = số đang mượn → SoLuongCon = 0
            };
            SachBll.Sua(sach);

            int slc = DbHelper.LaySoLuongCon(1);
            Assert.Equal(0, slc);
        }

        // -----------------------------------------------------------------
        // S06: Sửa sách 1 thành SoLuong = 0 (< 1 đang mượn) → Lỗi
        // -----------------------------------------------------------------
        [Fact]
        public void S06_SuaSoLuongNhoHonDangMuon_NemLoi()
        {
            var sach = new Sach
            {
                MaSach = 1,
                TenSach = "Lập trình C# căn bản",
                TacGia = "Nhiều tác giả",
                NamXB = 2020,
                MaNXB = 1,
                MaLoai = 1,
                SoLuong = 0
            };
            var ex = Assert.Throws<BusinessException>(() => SachBll.Sua(sach));
            Assert.Contains("đang cho mượn", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // S07: Xóa sách 4 (đã có trong phiếu) → Lỗi "đã có trong phiếu mượn"
        // -----------------------------------------------------------------
        [Fact]
        public void S07_XoaSachDaTrongPhieu_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(() => SachBll.Xoa(4));
            Assert.Contains("phiếu mượn", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // S08: Xóa sách 7 (chưa ai mượn) → thành công
        // -----------------------------------------------------------------
        [Fact]
        public void S08_XoaSachChuaMuon_ThanhCong()
        {
            SachBll.Xoa(7);
            int count = DbHelper.QueryInt("SELECT COUNT(*) FROM QuyenSach WHERE MaSach = 7");
            Assert.Equal(0, count);
        }

        // -----------------------------------------------------------------
        // S09: KiemTraConSach(4)/KiemTraConSach(7)/KiemTraConSach(999)
        //      → false / true / false
        // -----------------------------------------------------------------
        [Fact]
        public void S09_KiemTraConSach()
        {
            Assert.False(SachBll.KiemTraConSach(4));   // sách 4 hết (SoLuongCon=0)
            Assert.True(SachBll.KiemTraConSach(7));    // sách 7 còn (SoLuongCon=5)
            Assert.False(SachBll.KiemTraConSach(999)); // không tồn tại
        }
    }

    // =====================================================================
    // CA KIỂM THỬ ĐỘC GIẢ – DocGiaBLL
    // =====================================================================
    public class DocGiaTests : TestBase
    {
        private static DocGia TaoDocGiaMau(DateTime hanThe) => new DocGia
        {
            TenDG = "Test DocGia",
            NgaySinh = new DateTime(2000, 1, 1),
            DiaChi = "Hà Nội",
            Email = "test@example.com",
            GioiTinh = "Nam",
            HanThe = hanThe
        };

        // -----------------------------------------------------------------
        // D01: Thêm độc giả hợp lệ (thẻ hạn trong tương lai) → thành công
        // -----------------------------------------------------------------
        [Fact]
        public void D01_ThemDocGiaHopLe_ThanhCong()
        {
            var dg = TaoDocGiaMau(DateTime.Today.AddDays(365));
            int maDG = DocGiaBll.Them(dg);
            Assert.True(maDG > 0);
        }

        // -----------------------------------------------------------------
        // D02: Thêm độc giả có HanThe ở quá khứ → Lỗi "Hạn thẻ không được ở quá khứ"
        // -----------------------------------------------------------------
        [Fact]
        public void D02_HanTheQuaKhu_NemLoi()
        {
            var dg = TaoDocGiaMau(DateTime.Today.AddDays(-1));
            var ex = Assert.Throws<BusinessException>(() => DocGiaBll.Them(dg));
            Assert.Contains("hạn thẻ", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // D03: Email sai định dạng ("abc") → Lỗi "Email không đúng định dạng"
        // -----------------------------------------------------------------
        [Fact]
        public void D03_EmailSaiDinhDang_NemLoi()
        {
            var dg = TaoDocGiaMau(DateTime.Today.AddDays(100));
            dg.Email = "abc"; // không có @
            var ex = Assert.Throws<BusinessException>(() => DocGiaBll.Them(dg));
            Assert.Contains("email", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // D04: Sửa DG2 (thẻ hết hạn) để gia hạn thẻ → thành công
        // -----------------------------------------------------------------
        [Fact]
        public void D04_GiaHanThe_ThanhCong()
        {
            var docGiaDal = new QuanLyThuVien.DAL.DocGiaDAL();
            var dg2 = docGiaDal.GetById(2);
            Assert.NotNull(dg2);

            // Gia hạn thêm 1 năm
            dg2!.HanThe = DateTime.Today.AddDays(365);
            DocGiaBll.Sua(dg2);

            var dg2Sau = docGiaDal.GetById(2);
            Assert.True(dg2Sau!.HanThe >= DateTime.Today);
        }

        // -----------------------------------------------------------------
        // D05: Xóa DG3 (đã có phiếu) → Lỗi "đã có phiếu mượn"
        // -----------------------------------------------------------------
        [Fact]
        public void D05_XoaDG_DaCoPhieu_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(() => DocGiaBll.Xoa(3));
            Assert.Contains("phiếu mượn", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // D06: Xóa độc giả mới thêm ở D01 (chưa có phiếu) → thành công
        // -----------------------------------------------------------------
        [Fact]
        public void D06_XoaDocGiaMoi_ChuaCoPhieu_ThanhCong()
        {
            // Tự thêm độc giả mới (không phụ thuộc D01)
            var dg = TaoDocGiaMau(DateTime.Today.AddDays(365));
            int maDG = DocGiaBll.Them(dg);
            Assert.True(maDG > 0);

            // Xóa độc giả mới thêm
            DocGiaBll.Xoa(maDG);

            int count = DbHelper.QueryInt("SELECT COUNT(*) FROM DocGia WHERE MaDG = @ma", "@ma", maDG);
            Assert.Equal(0, count);
        }
    }

    // =====================================================================
    // CA KIỂM THỬ LOẠI SÁCH – LoaiSachBLL
    // =====================================================================
    public class LoaiSachTests : TestBase
    {
        // -----------------------------------------------------------------
        // L01: Xóa loại 1 (còn sách) → Lỗi "còn N đầu sách thuộc loại này"
        // -----------------------------------------------------------------
        [Fact]
        public void L01_XoaLoai_ConSach_NemLoi()
        {
            var ex = Assert.Throws<BusinessException>(() => LoaiSachBll.Xoa(1));
            Assert.Contains("đầu sách", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // L02: Thêm loại có đơn giá phạt âm → Lỗi "Đơn giá phạt không được âm"
        // -----------------------------------------------------------------
        [Fact]
        public void L02_DonGiaPhatAm_NemLoi()
        {
            var loai = new LoaiSach { TenLoai = "Loại Test", DonGiaPhat = -100m };
            var ex = Assert.Throws<BusinessException>(() => LoaiSachBll.Them(loai));
            Assert.Contains("đơn giá phạt", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        // -----------------------------------------------------------------
        // L03: Thêm loại tên rỗng → Lỗi "Tên loại sách không được để trống"
        // -----------------------------------------------------------------
        [Fact]
        public void L03_TenRong_NemLoi()
        {
            var loai = new LoaiSach { TenLoai = "", DonGiaPhat = 1000m };
            var ex = Assert.Throws<BusinessException>(() => LoaiSachBll.Them(loai));
            Assert.Contains("tên loại sách", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}
