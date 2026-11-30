using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI;

public partial class FrmMuonSach : Form
{
    private readonly List<Sach> cart = new();
    private bool loadingReaders;
    internal bool HasPendingBooks => cart.Count > 0;
    private ReaderOption? SelectedReader => cboReader.SelectedItem as ReaderOption;

    public FrmMuonSach()
    {
        InitializeComponent();
        Gui.StyleGrid(gridBooks); Gui.StyleGrid(gridCart);
        Gui.Column(gridBooks, nameof(Sach.MaSach), "Mã", 13, numeric: true);
        Gui.Column(gridBooks, nameof(Sach.TenSach), "Tên sách", 58);
        Gui.Column(gridBooks, nameof(Sach.SoLuongCon), "Còn kho", 19, "N0", true);
        Gui.Column(gridCart, nameof(Sach.MaSach), "Mã", 17, numeric: true);
        Gui.Column(gridCart, nameof(Sach.TenSach), "Tên sách", 83);
        gridBooks.CellFormatting += Books_CellFormatting;
        gridBooks.SelectionChanged += (_, _) => UpdateButtons();
        gridCart.SelectionChanged += (_, _) => UpdateButtons();
        txtReader.PlaceholderText = "Mã, tên hoặc email...";
        txtBooks.PlaceholderText = "Tên sách hoặc tác giả...";
        UpdateCart();
        UpdateRules();
    }

    private void Form_Load(object? sender, EventArgs e)
    {
        LoadReaders(); LoadBooks();
    }
    private void FindReader_Click(object? sender, EventArgs e) => LoadReaders();
    private void FindBooks_Click(object? sender, EventArgs e) => LoadBooks();
    private void Reader_KeyDown(object? sender, KeyEventArgs e) => Gui.EnterSearch(e, () => LoadReaders());
    private void Books_KeyDown(object? sender, KeyEventArgs e) => Gui.EnterSearch(e, LoadBooks);

    private void LoadReaders(int? preferredId = null)
    {
        loadingReaders = true;
        try
        {
            cboReader.DataSource = null;
            Gui.Try(this, () =>
            {
                var list = Services.DocGia.TimKiem(txtReader.Text).Select(r => new ReaderOption(r)).ToList();
                cboReader.DisplayMember = nameof(ReaderOption.Display);
                cboReader.ValueMember = nameof(ReaderOption.Id);
                cboReader.DataSource = list;
                cboReader.SelectedIndex = preferredId.HasValue ? list.FindIndex(r => r.Id == preferredId.Value) : (list.Count == 1 ? 0 : -1);
            });
        }
        finally { loadingReaders = false; }
        UpdateReader();
    }
    private void Reader_Changed(object? sender, EventArgs e) { if (!loadingReaders) UpdateReader(); }
    private void UpdateReader()
    {
        if (SelectedReader is { } option)
        {
            var date = option.Reader.HanThe.Date;
            bool expired = date < DateTime.Today;
            lblReaderInfo.Text = "Hạn thẻ: " + Gui.Date(date) + (expired ? " · Đã hết hạn" : " · Còn hiệu lực");
            lblReaderInfo.ForeColor = expired ? Color.Firebrick : Color.FromArgb(8, 126, 131);
        }
        else
        {
            lblReaderInfo.Text = "Chưa chọn độc giả.";
            lblReaderInfo.ForeColor = Color.FromArgb(83, 107, 126);
        }
        UpdateButtons();
    }
    private void LoadBooks()
    {
        Gui.Bind(gridBooks, null);
        Gui.Try(this, () => Gui.Bind(gridBooks, Services.Sach.TimKiem(txtBooks.Text)));
        UpdateButtons();
    }
    private void Books_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0 && gridBooks.Columns[e.ColumnIndex].Name == nameof(Sach.SoLuongCon) && e.Value is int stock && e.CellStyle != null)
            e.CellStyle.ForeColor = stock <= 0 ? Color.Firebrick : Color.FromArgb(36, 57, 77);
    }
    private void Add_Click(object? sender, EventArgs e) => AddSelectedBook();
    private void Books_DoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AddSelectedBook(); }
    private void AddSelectedBook()
    {
        if (Gui.Selected<Sach>(gridBooks) is not { } book) { Gui.Warn(this, "Vui lòng chọn sách."); return; }
        if (cart.Any(b => b.MaSach == book.MaSach)) { Gui.Warn(this, "Đầu sách này đã có trong phiếu."); return; }
        // Khong thay the kiem tra ton kho, han the, gioi han muon cua BLL.
        if (book.SoLuongCon <= 0) { Gui.Warn(this, "Sách đã hết trong kho."); return; }
        if (cart.Count >= QuyDinh.ToiDaSachMuon) { Gui.Warn(this, $"Danh sách không được vượt quá {QuyDinh.ToiDaSachMuon} đầu sách."); return; }
        cart.Add(book); UpdateCart();
    }
    private void Remove_Click(object? sender, EventArgs e)
    {
        if (Gui.Selected<Sach>(gridCart) is not { } book) return;
        cart.RemoveAll(b => b.MaSach == book.MaSach); UpdateCart();
    }
    private void ClearCart_Click(object? sender, EventArgs e)
    {
        if (cart.Count == 0 || !Gui.Confirm(this, "Bỏ toàn bộ sách đã chọn?")) return;
        cart.Clear(); UpdateCart();
    }
    private void UpdateCart()
    {
        Gui.Bind(gridCart, cart.ToList());
        lblStatus.Text = $"Đã chọn {cart.Count} đầu sách · Mỗi đầu sách chỉ được chọn một lần.";
        UpdateButtons();
    }
    private void UpdateButtons()
    {
        btnAdd.Enabled = Gui.Selected<Sach>(gridBooks) != null;
        btnRemove.Enabled = Gui.Selected<Sach>(gridCart) != null;
        btnClearCart.Enabled = cart.Count > 0;
        btnBorrow.Enabled = SelectedReader != null && cart.Count > 0;
    }
    private void UpdateRules()
    {
        lblRules.Text = $"Hạn trả dự kiến: {Gui.Date(DateTime.Today.AddDays(QuyDinh.SoNgayMuon))} · Tối đa {QuyDinh.ToiDaSachMuon} bản đang giữ.";
    }
    private void Borrow_Click(object? sender, EventArgs e)
    {
        if (SelectedReader is not { } reader || cart.Count == 0) { Gui.Warn(this, "Chọn độc giả và ít nhất một sách."); return; }
        UpdateRules();
        if (!Gui.Confirm(this, $"Lập phiếu mượn cho {reader.Display}?\nSố sách: {cart.Count}.")) return;
        int id = 0;
        // MaNV nullable theo CSDL va chu ky BLL; chua co dang nhap nen khong gan nhan vien gia.
        if (!Gui.Try(this, () => id = Services.MuonTra.TaoPhieuMuon(reader.Id, cart.Select(b => b.MaSach).ToList(), null))) return;
        cart.Clear(); UpdateCart();
        Gui.Info(this, $"Lập phiếu mượn thành công.\nMã phiếu: {id}\nNgày hẹn trả dự kiến: {Gui.Date(DateTime.Today.AddDays(QuyDinh.SoNgayMuon))}.");
        LoadBooks(); LoadReaders(reader.Id);
        lblStatus.Text = $"Đã tạo phiếu mượn mã {id}. Danh sách chọn đã được xóa.";
    }
}
