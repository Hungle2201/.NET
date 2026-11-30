using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI;

public partial class FrmSach : Form
{
    private int? editingId;
    private bool binding;
    private Dictionary<int, string> categoryNames = new();
    public FrmSach()
    {
        InitializeComponent();
        Gui.StyleGrid(grid);
        Gui.Column(grid, nameof(Sach.MaSach), "Mã", 10, numeric: true);
        Gui.Column(grid, nameof(Sach.TenSach), "Tên sách", 45);
        Gui.Column(grid, nameof(Sach.TacGia), "Tác giả", 27);
        Gui.Column(grid, nameof(Sach.MaLoai), "Loại sách", 23);
        Gui.Column(grid, nameof(Sach.NamXB), "Năm XB", 13, numeric: true);
        Gui.Column(grid, nameof(Sach.MaNXB), "Mã NXB", 12, numeric: true);
        Gui.Column(grid, nameof(Sach.SoLuong), "Tổng bản", 14, "N0", true);
        Gui.Column(grid, nameof(Sach.SoLuongCon), "Còn kho", 14, "N0", true);
        grid.CellFormatting += Grid_CellFormatting;
        txtSearch.PlaceholderText = "Tên sách hoặc tác giả...";
        ClearEditor();
    }
    private void Form_Load(object? sender, EventArgs e) => LoadData();
    private void Refresh_Click(object? sender, EventArgs e) { txtSearch.Clear(); LoadData(); }
    private void Search_Click(object? sender, EventArgs e) => LoadData();
    private void Search_KeyDown(object? sender, KeyEventArgs e) => Gui.EnterSearch(e, () => LoadData());
    private void New_Click(object? sender, EventArgs e) { ClearSelection(); txtTen.Focus(); }

    private void LoadData(int? selectId = null)
    {
        binding = true;
        try
        {
            ClearEditor(); Gui.Bind(grid, null);
            cboLoai.DataSource = null; categoryNames.Clear();
            if (!Gui.Try(this, () =>
            {
                var categories = Services.Loai.LayTatCa();
                categoryNames = categories.ToDictionary(c => c.MaLoai, c => c.TenLoai);
                cboLoai.DisplayMember = nameof(LoaiSach.TenLoai);
                cboLoai.ValueMember = nameof(LoaiSach.MaLoai);
                cboLoai.DataSource = categories;
                cboLoai.SelectedIndex = -1;
                var books = Services.Sach.TimKiem(txtSearch.Text);
                Gui.Bind(grid, books);
                lblStatus.Text = $"{books.Count} đầu sách · Số còn trong kho do BLL tự cập nhật.";
            })) lblStatus.Text = "Không tải được danh sách.";
        }
        finally { binding = false; }
        if (selectId.HasValue) Gui.SelectRow<Sach>(grid, x => x.MaSach == selectId.Value);
        ShowSelection();
    }
    private void ClearSelection()
    {
        binding = true;
        try { grid.CurrentCell = null; grid.ClearSelection(); ClearEditor(); }
        finally { binding = false; }
    }
    private void ClearEditor()
    {
        editingId = null; txtMa.Clear(); txtTen.Clear(); txtTacGia.Clear(); txtNam.Clear(); txtNXB.Clear();
        cboLoai.SelectedIndex = -1; numTong.Value = 0; txtCon.Text = "Tự tính";
        btnSave.Text = "Thêm sách"; btnDelete.Enabled = false;
    }
    private void Grid_SelectionChanged(object? sender, EventArgs e) { if (!binding) ShowSelection(); }
    private void ShowSelection()
    {
        if (Gui.Selected<Sach>(grid) is not { } s) return;
        editingId = s.MaSach;
        txtMa.Text = s.MaSach.ToString(); txtTen.Text = s.TenSach; txtTacGia.Text = s.TacGia ?? "";
        cboLoai.SelectedValue = s.MaLoai;
        txtNam.Text = s.NamXB?.ToString() ?? ""; txtNXB.Text = s.MaNXB?.ToString() ?? "";
        numTong.Value = s.SoLuong; txtCon.Text = Gui.Number(s.SoLuongCon);
        btnSave.Text = "Cập nhật"; btnDelete.Enabled = true;
    }
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == nameof(Sach.MaLoai) && e.Value is int id && categoryNames.TryGetValue(id, out string? name))
        { e.Value = name; e.FormattingApplied = true; }
    }
    private void Save_Click(object? sender, EventArgs e)
    {
        bool adding = !editingId.HasValue;
        int savedId = 0;
        if (!Gui.Try(this, () =>
        {
            if (cboLoai.SelectedValue is not int category) throw new BusinessException("Vui lòng chọn loại sách.");
            var data = new Sach
            {
                MaSach = editingId ?? 0, TenSach = txtTen.Text, TacGia = Gui.Optional(txtTacGia.Text)!,
                NamXB = Gui.OptionalInt(txtNam.Text, "Năm xuất bản"), MaNXB = Gui.OptionalInt(txtNXB.Text, "Mã nhà xuất bản"),
                MaLoai = category, SoLuong = decimal.ToInt32(numTong.Value)
            };
            if (adding) savedId = Services.Sach.Them(data);
            else { Services.Sach.Sua(data); savedId = data.MaSach; }
        })) return;
        Gui.Info(this, adding ? "Đã thêm sách." : "Đã cập nhật sách.");
        txtSearch.Clear(); LoadData(savedId);
    }
    private void Delete_Click(object? sender, EventArgs e)
    {
        if (editingId is not int id || !Gui.Confirm(this, $"Xóa sách mã {id}?")) return;
        if (!Gui.Try(this, () => Services.Sach.Xoa(id))) return;
        Gui.Info(this, "Đã xóa sách."); LoadData();
    }
}
