namespace QuanLyThuVien.GUI;

partial class FrmTrangChu
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Button btnRefresh = null!;
    private Panel pnlTitles = null!;
    private Label lblTitlesTitle = null!;
    private Label lblTitles = null!;
    private Panel pnlCopies = null!;
    private Label lblCopiesTitle = null!;
    private Label lblCopies = null!;
    private Panel pnlAvailable = null!;
    private Label lblAvailableTitle = null!;
    private Label lblAvailable = null!;
    private Panel pnlBorrowed = null!;
    private Label lblBorrowedTitle = null!;
    private Label lblBorrowed = null!;
    private Panel pnlReaders = null!;
    private Label lblReadersTitle = null!;
    private Label lblReaders = null!;
    private Panel pnlExpired = null!;
    private Label lblExpiredTitle = null!;
    private Label lblExpired = null!;
    private Panel pnlInfo = null!;
    private Label lblInfoTitle = null!;
    private Label lblInfo = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        lblSubtitle = new Label();
        btnRefresh = new Button();
        pnlTitles = new Panel();
        lblTitlesTitle = new Label();
        lblTitles = new Label();
        pnlCopies = new Panel();
        lblCopiesTitle = new Label();
        lblCopies = new Label();
        pnlAvailable = new Panel();
        lblAvailableTitle = new Label();
        lblAvailable = new Label();
        pnlBorrowed = new Panel();
        lblBorrowedTitle = new Label();
        lblBorrowed = new Label();
        pnlReaders = new Panel();
        lblReadersTitle = new Label();
        lblReaders = new Label();
        pnlExpired = new Panel();
        lblExpiredTitle = new Label();
        lblExpired = new Label();
        pnlInfo = new Panel();
        lblInfoTitle = new Label();
        lblInfo = new Label();
        lblStatus = new Label();
        pnlTitles.SuspendLayout();
        pnlCopies.SuspendLayout();
        pnlAvailable.SuspendLayout();
        pnlBorrowed.SuspendLayout();
        pnlReaders.SuspendLayout();
        pnlExpired.SuspendLayout();
        pnlInfo.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(22, 15);
        lblTitle.Size = new Size(890, 40);
        lblTitle.TabIndex = 0;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Text = "Tổng quan thư viện";
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(24, 51, 76);
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblSubtitle
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Location = new Point(24, 59);
        lblSubtitle.Size = new Size(884, 29);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.Text = "Dữ liệu tổng hợp từ danh mục sách và độc giả hiện có.";
        lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // btnRefresh
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Location = new Point(24, 99);
        btnRefresh.Size = new Size(116, 35);
        btnRefresh.TabIndex = 2;
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRefresh.Text = "Làm mới";
        btnRefresh.BackColor = Color.FromArgb(23, 106, 148);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.FlatAppearance.BorderSize = 0;
        // pnlTitles
        pnlTitles.Name = "pnlTitles";
        pnlTitles.Location = new Point(24, 157);
        pnlTitles.Size = new Size(256, 122);
        pnlTitles.TabIndex = 3;
        pnlTitles.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlTitles.BackColor = Color.FromArgb(255, 255, 255);
        // lblTitlesTitle
        lblTitlesTitle.Name = "lblTitlesTitle";
        lblTitlesTitle.Location = new Point(16, 12);
        lblTitlesTitle.Size = new Size(224, 26);
        lblTitlesTitle.TabIndex = 4;
        lblTitlesTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitlesTitle.Text = "Đầu sách";
        lblTitlesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitlesTitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblTitlesTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblTitles
        lblTitles.Name = "lblTitles";
        lblTitles.Location = new Point(16, 48);
        lblTitles.Size = new Size(224, 57);
        lblTitles.TabIndex = 5;
        lblTitles.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitles.Text = "—";
        lblTitles.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
        lblTitles.ForeColor = Color.FromArgb(23, 106, 148);
        lblTitles.TextAlign = ContentAlignment.MiddleLeft;
        // pnlCopies
        pnlCopies.Name = "pnlCopies";
        pnlCopies.Location = new Point(298, 157);
        pnlCopies.Size = new Size(256, 122);
        pnlCopies.TabIndex = 6;
        pnlCopies.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlCopies.BackColor = Color.FromArgb(255, 255, 255);
        // lblCopiesTitle
        lblCopiesTitle.Name = "lblCopiesTitle";
        lblCopiesTitle.Location = new Point(16, 12);
        lblCopiesTitle.Size = new Size(224, 26);
        lblCopiesTitle.TabIndex = 7;
        lblCopiesTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCopiesTitle.Text = "Tổng số bản";
        lblCopiesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCopiesTitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblCopiesTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblCopies
        lblCopies.Name = "lblCopies";
        lblCopies.Location = new Point(16, 48);
        lblCopies.Size = new Size(224, 57);
        lblCopies.TabIndex = 8;
        lblCopies.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCopies.Text = "—";
        lblCopies.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
        lblCopies.ForeColor = Color.FromArgb(23, 106, 148);
        lblCopies.TextAlign = ContentAlignment.MiddleLeft;
        // pnlAvailable
        pnlAvailable.Name = "pnlAvailable";
        pnlAvailable.Location = new Point(572, 157);
        pnlAvailable.Size = new Size(256, 122);
        pnlAvailable.TabIndex = 9;
        pnlAvailable.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlAvailable.BackColor = Color.FromArgb(255, 255, 255);
        // lblAvailableTitle
        lblAvailableTitle.Name = "lblAvailableTitle";
        lblAvailableTitle.Location = new Point(16, 12);
        lblAvailableTitle.Size = new Size(224, 26);
        lblAvailableTitle.TabIndex = 10;
        lblAvailableTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAvailableTitle.Text = "Bản còn trong kho";
        lblAvailableTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAvailableTitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblAvailableTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblAvailable
        lblAvailable.Name = "lblAvailable";
        lblAvailable.Location = new Point(16, 48);
        lblAvailable.Size = new Size(224, 57);
        lblAvailable.TabIndex = 11;
        lblAvailable.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAvailable.Text = "—";
        lblAvailable.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
        lblAvailable.ForeColor = Color.FromArgb(23, 106, 148);
        lblAvailable.TextAlign = ContentAlignment.MiddleLeft;
        // pnlBorrowed
        pnlBorrowed.Name = "pnlBorrowed";
        pnlBorrowed.Location = new Point(24, 299);
        pnlBorrowed.Size = new Size(256, 122);
        pnlBorrowed.TabIndex = 12;
        pnlBorrowed.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBorrowed.BackColor = Color.FromArgb(255, 255, 255);
        // lblBorrowedTitle
        lblBorrowedTitle.Name = "lblBorrowedTitle";
        lblBorrowedTitle.Location = new Point(16, 12);
        lblBorrowedTitle.Size = new Size(224, 26);
        lblBorrowedTitle.TabIndex = 13;
        lblBorrowedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBorrowedTitle.Text = "Bản đang mượn";
        lblBorrowedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBorrowedTitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblBorrowedTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblBorrowed
        lblBorrowed.Name = "lblBorrowed";
        lblBorrowed.Location = new Point(16, 48);
        lblBorrowed.Size = new Size(224, 57);
        lblBorrowed.TabIndex = 14;
        lblBorrowed.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBorrowed.Text = "—";
        lblBorrowed.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
        lblBorrowed.ForeColor = Color.FromArgb(23, 106, 148);
        lblBorrowed.TextAlign = ContentAlignment.MiddleLeft;
        // pnlReaders
        pnlReaders.Name = "pnlReaders";
        pnlReaders.Location = new Point(298, 299);
        pnlReaders.Size = new Size(256, 122);
        pnlReaders.TabIndex = 15;
        pnlReaders.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlReaders.BackColor = Color.FromArgb(255, 255, 255);
        // lblReadersTitle
        lblReadersTitle.Name = "lblReadersTitle";
        lblReadersTitle.Location = new Point(16, 12);
        lblReadersTitle.Size = new Size(224, 26);
        lblReadersTitle.TabIndex = 16;
        lblReadersTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblReadersTitle.Text = "Độc giả";
        lblReadersTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReadersTitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblReadersTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblReaders
        lblReaders.Name = "lblReaders";
        lblReaders.Location = new Point(16, 48);
        lblReaders.Size = new Size(224, 57);
        lblReaders.TabIndex = 17;
        lblReaders.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblReaders.Text = "—";
        lblReaders.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
        lblReaders.ForeColor = Color.FromArgb(23, 106, 148);
        lblReaders.TextAlign = ContentAlignment.MiddleLeft;
        // pnlExpired
        pnlExpired.Name = "pnlExpired";
        pnlExpired.Location = new Point(572, 299);
        pnlExpired.Size = new Size(256, 122);
        pnlExpired.TabIndex = 18;
        pnlExpired.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlExpired.BackColor = Color.FromArgb(255, 255, 255);
        // lblExpiredTitle
        lblExpiredTitle.Name = "lblExpiredTitle";
        lblExpiredTitle.Location = new Point(16, 12);
        lblExpiredTitle.Size = new Size(224, 26);
        lblExpiredTitle.TabIndex = 19;
        lblExpiredTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblExpiredTitle.Text = "Thẻ hết hạn";
        lblExpiredTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblExpiredTitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblExpiredTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblExpired
        lblExpired.Name = "lblExpired";
        lblExpired.Location = new Point(16, 48);
        lblExpired.Size = new Size(224, 57);
        lblExpired.TabIndex = 20;
        lblExpired.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblExpired.Text = "—";
        lblExpired.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
        lblExpired.ForeColor = Color.FromArgb(23, 106, 148);
        lblExpired.TextAlign = ContentAlignment.MiddleLeft;
        // pnlInfo
        pnlInfo.Name = "pnlInfo";
        pnlInfo.Location = new Point(24, 461);
        pnlInfo.Size = new Size(826, 114);
        pnlInfo.TabIndex = 21;
        pnlInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlInfo.BackColor = Color.FromArgb(255, 255, 255);
        // lblInfoTitle
        lblInfoTitle.Name = "lblInfoTitle";
        lblInfoTitle.Location = new Point(15, 12);
        lblInfoTitle.Size = new Size(780, 30);
        lblInfoTitle.TabIndex = 22;
        lblInfoTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblInfoTitle.Text = "Hướng dẫn sử dụng";
        lblInfoTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblInfoTitle.ForeColor = Color.FromArgb(24, 51, 76);
        lblInfoTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblInfo
        lblInfo.Name = "lblInfo";
        lblInfo.Location = new Point(15, 45);
        lblInfo.Size = new Size(790, 57);
        lblInfo.TabIndex = 23;
        lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblInfo.Text = "Chọn chức năng bên trái để quản lý danh mục, lập phiếu mượn hoặc trả sách.\nBáo cáo lịch sử, thu tiền phạt và phân quyền chưa được triển khai.";
        lblInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblInfo.ForeColor = Color.FromArgb(83, 107, 126);
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        // lblStatus
        lblStatus.Name = "lblStatus";
        lblStatus.Location = new Point(24, 642);
        lblStatus.Size = new Size(910, 27);
        lblStatus.TabIndex = 24;
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Text = "Chưa tải dữ liệu.";
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblStatus.ForeColor = Color.FromArgb(83, 107, 126);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        pnlTitles.Controls.Add(lblTitlesTitle);
        pnlTitles.Controls.Add(lblTitles);
        pnlCopies.Controls.Add(lblCopiesTitle);
        pnlCopies.Controls.Add(lblCopies);
        pnlAvailable.Controls.Add(lblAvailableTitle);
        pnlAvailable.Controls.Add(lblAvailable);
        pnlBorrowed.Controls.Add(lblBorrowedTitle);
        pnlBorrowed.Controls.Add(lblBorrowed);
        pnlReaders.Controls.Add(lblReadersTitle);
        pnlReaders.Controls.Add(lblReaders);
        pnlExpired.Controls.Add(lblExpiredTitle);
        pnlExpired.Controls.Add(lblExpired);
        pnlInfo.Controls.Add(lblInfoTitle);
        pnlInfo.Controls.Add(lblInfo);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(btnRefresh);
        Controls.Add(pnlTitles);
        Controls.Add(pnlCopies);
        Controls.Add(pnlAvailable);
        Controls.Add(pnlBorrowed);
        Controls.Add(pnlReaders);
        Controls.Add(pnlExpired);
        Controls.Add(pnlInfo);
        Controls.Add(lblStatus);
        btnRefresh.Click += Refresh_Click;
        Load += Form_Load;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(960, 680);
        BackColor = Color.FromArgb(243, 246, 250);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(36, 57, 77);
        Text = "Trang chủ";
        Name = "FrmTrangChu";
        pnlTitles.ResumeLayout(false);
        pnlTitles.PerformLayout();
        pnlCopies.ResumeLayout(false);
        pnlCopies.PerformLayout();
        pnlAvailable.ResumeLayout(false);
        pnlAvailable.PerformLayout();
        pnlBorrowed.ResumeLayout(false);
        pnlBorrowed.PerformLayout();
        pnlReaders.ResumeLayout(false);
        pnlReaders.PerformLayout();
        pnlExpired.ResumeLayout(false);
        pnlExpired.PerformLayout();
        pnlInfo.ResumeLayout(false);
        pnlInfo.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
