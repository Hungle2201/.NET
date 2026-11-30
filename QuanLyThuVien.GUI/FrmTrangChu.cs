namespace QuanLyThuVien.GUI;

public partial class FrmTrangChu : Form
{
    public FrmTrangChu() => InitializeComponent();
    private void Form_Load(object? sender, EventArgs e) => RefreshData();
    private void Refresh_Click(object? sender, EventArgs e) => RefreshData();

    private void RefreshData()
    {
        if (Gui.Try(this, () =>
        {
            var books = Services.Sach.TimKiem("");
            var readers = Services.DocGia.TimKiem("");
            lblTitles.Text = Gui.Number(books.Count);
            lblCopies.Text = Gui.Number(books.Sum(b => (long)b.SoLuong));
            lblAvailable.Text = Gui.Number(books.Sum(b => (long)b.SoLuongCon));
            lblBorrowed.Text = Gui.Number(books.Sum(b => (long)b.SoLuong - b.SoLuongCon));
            lblReaders.Text = Gui.Number(readers.Count);
            lblExpired.Text = Gui.Number(readers.Count(d => d.HanThe.Date < DateTime.Today));
            lblStatus.Text = "Cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy", Gui.Vi) + " · Số bản đang mượn = tổng số bản − số còn trong kho.";
        })) return;
        lblTitles.Text = lblCopies.Text = lblAvailable.Text = lblBorrowed.Text = lblReaders.Text = lblExpired.Text = "—";
        lblStatus.Text = "Không tải được dữ liệu. Kiểm tra SQL Server rồi chọn Làm mới.";
    }
}
