using System.Data;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI;

public partial class FrmTraSach : Form
{
    private bool loadingReaders;
    private ReaderOption? SelectedReader => cboReader.SelectedItem as ReaderOption;

    public FrmTraSach()
    {
        InitializeComponent();
        Gui.StyleGrid(grid);
        Gui.Column(grid, "MaPM", "Mã phiếu", 15, numeric: true);
        Gui.Column(grid, "MaSach", "Mã sách", 14, numeric: true);
        Gui.Column(grid, "TenSach", "Tên sách", 42);
        Gui.Column(grid, "NgayMuon", "Ngày mượn", 20, "dd/MM/yyyy");
        Gui.Column(grid, "NgayHenTra", "Hẹn trả", 20, "dd/MM/yyyy");
        Gui.Column(grid, "SoNgayTre", "Ngày trễ", 13, numeric: true);
        grid.CellFormatting += Grid_CellFormatting;
        txtReader.PlaceholderText = "Mã, tên hoặc email...";
        lblNormal.Text = QuyDinh.TinhTrangMacDinh;
        UpdateButtons();
    }
    private void Form_Load(object? sender, EventArgs e) => LoadReaders();
    private void FindReader_Click(object? sender, EventArgs e) => LoadReaders();
    private void Reader_KeyDown(object? sender, KeyEventArgs e) => Gui.EnterSearch(e, LoadReaders);
    private void Refresh_Click(object? sender, EventArgs e) => LoadLoans();
    private void Reader_Changed(object? sender, EventArgs e) { if (!loadingReaders) LoadLoans(); }
    private void Grid_SelectionChanged(object? sender, EventArgs e) => UpdateButtons();

    private void LoadReaders()
    {
        loadingReaders = true;
        try
        {
            cboReader.DataSource = null;
            Gui.Bind(grid, null);
            Gui.Try(this, () =>
            {
                var list = Services.DocGia.TimKiem(txtReader.Text).Select(r => new ReaderOption(r)).ToList();
                cboReader.DisplayMember = nameof(ReaderOption.Display);
                cboReader.ValueMember = nameof(ReaderOption.Id);
                cboReader.DataSource = list;
                cboReader.SelectedIndex = list.Count == 1 ? 0 : -1;
            });
        }
        finally { loadingReaders = false; }
        LoadLoans();
    }
    private void LoadLoans()
    {
        Gui.Bind(grid, null);
        if (SelectedReader is not { } reader)
        {
            lblReaderInfo.Text = "Chưa chọn độc giả.";
            lblStatus.Text = "Chọn độc giả để tra cứu sách chưa trả.";
            UpdateButtons(); return;
        }
        // The het han khong chan tra sach; giu dung hanh vi BLL hien tai.
        lblReaderInfo.Text = "Độc giả: " + reader.Display + " · Hạn thẻ: " + Gui.Date(reader.Reader.HanThe);
        if (!Gui.Try(this, () =>
        {
            DataTable loans = Services.MuonTra.LayDanhSachChuaTra(reader.Id);
            // Chi bo sung cot hien thi tren DataTable cua GUI, khong sua DB/DAL.
            loans.Columns.Add("SoNgayTre", typeof(int));
            int overdue = 0;
            foreach (DataRow row in loans.Rows)
            {
                MuonTraBLL.TinhTienPhat(Convert.ToDateTime(row["NgayHenTra"]), DateTime.Today, 0m, out int late);
                row["SoNgayTre"] = late;
                if (late > 0) overdue++;
            }
            Gui.Bind(grid, loans);
            lblStatus.Text = $"{loans.Rows.Count} sách chưa trả · {overdue} sách quá hạn.";
        })) lblStatus.Text = "Không tải được danh sách sách chưa trả.";
        UpdateButtons();
    }
    private void UpdateButtons()
    {
        btnRefresh.Enabled = SelectedReader != null;
        btnReturn.Enabled = SelectedReader != null && Gui.Selected<DataRowView>(grid) != null;
    }
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "SoNgayTre" && e.Value is int days && e.CellStyle != null)
            e.CellStyle.ForeColor = days > 0 ? Color.Firebrick : Color.FromArgb(36, 57, 77);
    }
    private void Return_Click(object? sender, EventArgs e)
    {
        if (SelectedReader == null || Gui.Selected<DataRowView>(grid) is not { } row) return;
        int loanId = Convert.ToInt32(row["MaPM"]);
        int bookId = Convert.ToInt32(row["MaSach"]);
        string name = Convert.ToString(row["TenSach"]) ?? "";
        if (!Gui.Confirm(this, $"Xác nhận trả sách '{name}' (phiếu {loanId}) với tình trạng bình thường?")) return;
        Phat? fine = null;
        // Chi xu ly sach tra binh thuong; khong cung cap chuc nang mat/hong khi quy tac chua chot.
        if (!Gui.Try(this, () => fine = Services.MuonTra.TraSach(loanId, bookId, QuyDinh.TinhTrangMacDinh))) return;
        string message = fine == null
            ? "Đã trả sách thành công.\nKhông phát sinh khoản phạt theo BLL."
            : $"Đã trả sách thành công.\nMã khoản phạt: {fine.MaPhat}\nSố ngày trễ: {fine.SoNgayTre}\nTiền phạt phát sinh: {Gui.Money(fine.SoTien)}\nChưa ghi nhận thanh toán tiền phạt.";
        Gui.Info(this, message);
        LoadLoans();
    }
}
