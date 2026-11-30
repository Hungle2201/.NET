using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI;

public partial class FrmDocGia : Form
{
    private int? editingId;
    private bool binding;
    public FrmDocGia()
    {
        InitializeComponent();
        Gui.StyleGrid(grid);
        Gui.Column(grid, nameof(DocGia.MaDG), "Mã", 10, numeric: true);
        Gui.Column(grid, nameof(DocGia.TenDG), "Họ và tên", 34);
        Gui.Column(grid, nameof(DocGia.NgaySinh), "Ngày sinh", 19, "dd/MM/yyyy");
        Gui.Column(grid, nameof(DocGia.GioiTinh), "Giới tính", 12);
        Gui.Column(grid, nameof(DocGia.DiaChi), "Địa chỉ", 28);
        Gui.Column(grid, nameof(DocGia.Email), "Email", 33);
        Gui.Column(grid, nameof(DocGia.HanThe), "Hạn thẻ", 19, "dd/MM/yyyy");
        grid.CellFormatting += Grid_CellFormatting;
        cboGioiTinh.Items.AddRange(new object[] { "", "Nam", "Nữ", "Khác" });
        txtSearch.PlaceholderText = "Mã, họ tên hoặc email...";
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
            if (!Gui.Try(this, () =>
            {
                var readers = Services.DocGia.TimKiem(txtSearch.Text);
                Gui.Bind(grid, readers);
                lblStatus.Text = $"{readers.Count} độc giả · Hạn thẻ hết hiệu lực được tô đỏ.";
            })) lblStatus.Text = "Không tải được danh sách.";
        }
        finally { binding = false; }
        if (selectId.HasValue) Gui.SelectRow<DocGia>(grid, x => x.MaDG == selectId.Value);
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
        editingId = null; txtMa.Clear(); txtTen.Clear(); txtDiaChi.Clear(); txtEmail.Clear();
        cboGioiTinh.SelectedIndex = 0;
        dtNgaySinh.Value = DateTime.Today; dtNgaySinh.Checked = false;
        dtHanThe.Value = DateTime.Today;
        btnSave.Text = "Thêm độc giả"; btnDelete.Enabled = false;
    }
    private void Grid_SelectionChanged(object? sender, EventArgs e) { if (!binding) ShowSelection(); }
    private void ShowSelection()
    {
        if (Gui.Selected<DocGia>(grid) is not { } d) return;
        editingId = d.MaDG; txtMa.Text = d.MaDG.ToString(); txtTen.Text = d.TenDG;
        txtDiaChi.Text = d.DiaChi ?? ""; txtEmail.Text = d.Email ?? "";
        string gender = d.GioiTinh ?? "";
        if (!cboGioiTinh.Items.Contains(gender)) cboGioiTinh.Items.Add(gender);
        cboGioiTinh.SelectedItem = gender;
        dtNgaySinh.Value = d.NgaySinh ?? DateTime.Today; dtNgaySinh.Checked = d.NgaySinh.HasValue;
        dtHanThe.Value = d.HanThe;
        btnSave.Text = "Cập nhật"; btnDelete.Enabled = true;
    }
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == nameof(DocGia.HanThe) && e.Value is DateTime date && e.CellStyle != null)
            e.CellStyle.ForeColor = date.Date < DateTime.Today ? Color.Firebrick : Color.FromArgb(36, 57, 77);
    }
    private void Save_Click(object? sender, EventArgs e)
    {
        bool adding = !editingId.HasValue;
        int savedId = 0;
        if (!Gui.Try(this, () =>
        {
            var data = new DocGia
            {
                MaDG = editingId ?? 0, TenDG = txtTen.Text, DiaChi = Gui.Optional(txtDiaChi.Text)!,
                Email = Gui.Optional(txtEmail.Text)!, GioiTinh = Gui.Optional(cboGioiTinh.SelectedItem as string ?? "")!,
                NgaySinh = dtNgaySinh.Checked ? dtNgaySinh.Value.Date : null,
                HanThe = dtHanThe.Value.Date
            };
            if (adding) savedId = Services.DocGia.Them(data);
            else { Services.DocGia.Sua(data); savedId = data.MaDG; }
        })) return;
        Gui.Info(this, adding ? "Đã thêm độc giả." : "Đã cập nhật độc giả.");
        txtSearch.Clear(); LoadData(savedId);
    }
    private void Delete_Click(object? sender, EventArgs e)
    {
        if (editingId is not int id || !Gui.Confirm(this, $"Xóa độc giả mã {id}?")) return;
        if (!Gui.Try(this, () => Services.DocGia.Xoa(id))) return;
        Gui.Info(this, "Đã xóa độc giả."); LoadData();
    }
}
