namespace QuanLyThuVien.GUI;

public partial class Form1 : Form
{
    private Form? currentPage;
    private Button? currentButton;

    public Form1() => InitializeComponent();

    private void Form1_Load(object? sender, EventArgs e) => OpenPage(new FrmTrangChu(), btnHome);
    private void Home_Click(object? sender, EventArgs e) => OpenPage(new FrmTrangChu(), btnHome);
    private void Loai_Click(object? sender, EventArgs e) => OpenPage(new FrmLoaiSach(), btnLoai);
    private void Sach_Click(object? sender, EventArgs e) => OpenPage(new FrmSach(), btnSach);
    private void DocGia_Click(object? sender, EventArgs e) => OpenPage(new FrmDocGia(), btnDocGia);
    private void Muon_Click(object? sender, EventArgs e) => OpenPage(new FrmMuonSach(), btnMuon);
    private void Tra_Click(object? sender, EventArgs e) => OpenPage(new FrmTraSach(), btnTra);
    private void Exit_Click(object? sender, EventArgs e) => Close();

    private void OpenPage(Form page, Button menu)
    {
        if (currentPage?.GetType() == page.GetType()) { page.Dispose(); return; }
        // Canh bao neu dang lap phieu muon chua luu.
        if (currentPage is FrmMuonSach borrowing && borrowing.HasPendingBooks &&
            !Gui.Confirm(this, "Phiếu mượn chưa được xác nhận. Rời màn hình sẽ bỏ danh sách đã chọn. Tiếp tục?"))
        { page.Dispose(); return; }
        if (currentPage != null)
        {
            pnlContent.Controls.Remove(currentPage);
            currentPage.Dispose();
        }
        if (currentButton != null) currentButton.BackColor = Color.FromArgb(24, 51, 76);
        currentPage = page;
        currentButton = menu;
        currentButton.BackColor = Color.FromArgb(23, 106, 148);
        page.TopLevel = false;
        page.FormBorderStyle = FormBorderStyle.None;
        page.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(page);
        page.Show();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && currentPage is FrmMuonSach borrowing && borrowing.HasPendingBooks &&
            !Gui.Confirm(this, "Phiếu mượn chưa được xác nhận. Bạn có muốn thoát không?"))
            e.Cancel = true;
        base.OnFormClosing(e);
    }
}
