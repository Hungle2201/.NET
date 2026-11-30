using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI;

public partial class FrmLoaiSach : Form
{
    private int? editingId;
    private bool binding;
    public FrmLoaiSach()
    {
        InitializeComponent();
        Gui.StyleGrid(grid);
        Gui.Column(grid, nameof(LoaiSach.MaLoai), "Mã loại", 18, numeric: true);
        Gui.Column(grid, nameof(LoaiSach.TenLoai), "Tên loại sách", 52);
        Gui.Column(grid, nameof(LoaiSach.DonGiaPhat), "Phạt/ngày (đ)", 30, "N0", true);
        txtSearch.PlaceholderText = "Nhập tên hoặc mã loại...";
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
            ClearEditor();
            Gui.Bind(grid, null);
            if (!Gui.Try(this, () =>
            {
                var list = Services.Loai.LayTatCa();
                string key = txtSearch.Text.Trim();
                if (key.Length > 0)
                    list = list.Where(x => x.TenLoai.Contains(key, StringComparison.CurrentCultureIgnoreCase) || x.MaLoai.ToString() == key).ToList();
                Gui.Bind(grid, list);
                lblStatus.Text = $"{list.Count} loại sách · Chọn dòng để cập nhật hoặc xóa.";
            })) lblStatus.Text = "Không tải được danh sách.";
        }
        finally { binding = false; }
        if (selectId.HasValue) Gui.SelectRow<LoaiSach>(grid, x => x.MaLoai == selectId.Value);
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
        editingId = null;
        txtMa.Clear(); txtTen.Clear(); numPhat.Value = 0;
        btnSave.Text = "Thêm loại"; btnDelete.Enabled = false;
    }
    private void Grid_SelectionChanged(object? sender, EventArgs e) { if (!binding) ShowSelection(); }
    private void ShowSelection()
    {
        if (Gui.Selected<LoaiSach>(grid) is not { } row) return;
        editingId = row.MaLoai;
        txtMa.Text = row.MaLoai.ToString(); txtTen.Text = row.TenLoai;
        numPhat.Value = Math.Clamp(row.DonGiaPhat, numPhat.Minimum, numPhat.Maximum);
        btnSave.Text = "Cập nhật"; btnDelete.Enabled = true;
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        int savedId = 0;
        bool adding = !editingId.HasValue;
        if (!Gui.Try(this, () =>
        {
            var data = new LoaiSach { MaLoai = editingId ?? 0, TenLoai = txtTen.Text, DonGiaPhat = numPhat.Value };
            if (adding) savedId = Services.Loai.Them(data);
            else { Services.Loai.Sua(data); savedId = data.MaLoai; }
        })) return;
        Gui.Info(this, adding ? "Đã thêm loại sách." : "Đã cập nhật loại sách.");
        txtSearch.Clear(); LoadData(savedId);
    }
    private void Delete_Click(object? sender, EventArgs e)
    {
        if (editingId is not int id || !Gui.Confirm(this, $"Xóa loại sách mã {id}?")) return;
        if (!Gui.Try(this, () => Services.Loai.Xoa(id))) return;
        Gui.Info(this, "Đã xóa loại sách."); LoadData();
    }
}
