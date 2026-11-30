using System.Data.Common;
using System.Globalization;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI;

// Composition root cua GUI: khoi tao dung cac implementation TV1/TV2 da cung cap.
internal static class Services
{
    internal static readonly LoaiSachDAL LoaiDal = new();
    internal static readonly SachDAL SachDal = new();
    internal static readonly DocGiaDAL DocGiaDal = new();
    internal static readonly LoaiSachBLL Loai = new(LoaiDal);
    internal static readonly SachBLL Sach = new(SachDal, LoaiDal);
    internal static readonly DocGiaBLL DocGia = new(DocGiaDal);
    internal static readonly MuonTraBLL MuonTra = new(DocGiaDal, SachDal, new MuonTraDAL(), new PhatDAL());
}

internal static class Gui
{
    internal static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
    internal static string Money(decimal value) => value.ToString("N0", Vi) + " đ";
    internal static string Number(long value) => value.ToString("N0", Vi);
    internal static string Date(DateTime value) => value.ToString("dd/MM/yyyy", Vi);
    internal static string? Optional(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    // Khong nuot loi nghiep vu. Chi bao thanh cong neu BLL da tra ve thanh cong.
    internal static bool Try(Form owner, Action action)
    {
        var old = owner.Cursor;
        try
        {
            owner.Cursor = Cursors.WaitCursor;
            action();
            return true;
        }
        catch (BusinessException ex) { Warn(owner, ex.Message); }
        catch (DbException ex)
        {
            Error(owner, "Không thể hoàn thành thao tác với SQL Server. Kiểm tra kết nối, dữ liệu và ràng buộc CSDL.\n\n" + ex.Message);
        }
        catch (Exception ex) { Error(owner, "Không thể hoàn thành thao tác.\n\n" + ex.Message); }
        finally { owner.Cursor = old; }
        return false;
    }
    internal static void Warn(Form owner, string text) => MessageBox.Show(owner, text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    internal static void Error(Form owner, string text) => MessageBox.Show(owner, text, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    internal static void Info(Form owner, string text) => MessageBox.Show(owner, text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    internal static bool Confirm(Form owner, string text) => MessageBox.Show(owner, text, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    internal static int? OptionalInt(string input, string label)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        if (!int.TryParse(input.Trim(), out int value) || value <= 0)
            throw new BusinessException(label + " phải là số nguyên dương hoặc để trống.");
        return value;
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(24, 51, 76), ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold), WrapMode = DataGridViewTriState.True,
            SelectionBackColor = Color.FromArgb(24, 51, 76), SelectionForeColor = Color.White
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            ForeColor = Color.FromArgb(36, 57, 77), BackColor = Color.White,
            SelectionBackColor = Color.FromArgb(209, 231, 244), SelectionForeColor = Color.FromArgb(24, 51, 76),
            NullValue = ""
        };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 247, 250);
        grid.GridColor = Color.FromArgb(222, 230, 237);
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
    }

    internal static void Column(DataGridView grid, string property, string title, float weight, string? format = null, bool numeric = false)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = property, DataPropertyName = property, HeaderText = title,
            FillWeight = weight, MinimumWidth = 48, ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format != null) column.DefaultCellStyle.Format = format;
        column.DefaultCellStyle.FormatProvider = Vi;
        if (numeric) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(column);
    }

    internal static void Bind(DataGridView grid, object? source)
    {
        grid.DataSource = null;
        grid.DataSource = source;
        grid.CurrentCell = null;
        grid.ClearSelection();
    }

    internal static T? Selected<T>(DataGridView grid) where T : class =>
        grid.SelectedRows.Count == 1 ? grid.SelectedRows[0].DataBoundItem as T : null;

    internal static void SelectRow<T>(DataGridView grid, Func<T, bool> predicate) where T : class
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.DataBoundItem is T value && predicate(value))
            {
                grid.CurrentCell = row.Cells[0];
                row.Selected = true;
                return;
            }
        }
    }

    internal static void EnterSearch(KeyEventArgs e, Action search)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.Handled = true;
        e.SuppressKeyPress = true;
        search();
    }
}

internal sealed record ReaderOption(DocGia Reader)
{
    public string Display => $"{Reader.MaDG} - {Reader.TenDG}";
    public int Id => Reader.MaDG;
}
