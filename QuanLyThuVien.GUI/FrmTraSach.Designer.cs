namespace QuanLyThuVien.GUI;

partial class FrmTraSach
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlReader = null!;
    private Label lblFindReader = null!;
    private TextBox txtReader = null!;
    private Button btnFindReader = null!;
    private Label lblReader = null!;
    private ComboBox cboReader = null!;
    private Label lblReaderInfo = null!;
    private Label lblList = null!;
    private Button btnRefresh = null!;
    private DataGridView grid = null!;
    private Panel pnlReturn = null!;
    private Label lblCondition = null!;
    private Label lblNormal = null!;
    private Label lblNote = null!;
    private Button btnReturn = null!;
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
        pnlReader = new Panel();
        lblFindReader = new Label();
        txtReader = new TextBox();
        btnFindReader = new Button();
        lblReader = new Label();
        cboReader = new ComboBox();
        lblReaderInfo = new Label();
        lblList = new Label();
        btnRefresh = new Button();
        grid = new DataGridView();
        pnlReturn = new Panel();
        lblCondition = new Label();
        lblNormal = new Label();
        lblNote = new Label();
        btnReturn = new Button();
        lblStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlReader.SuspendLayout();
        pnlReturn.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(22, 15);
        lblTitle.Size = new Size(890, 40);
        lblTitle.TabIndex = 0;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Text = "Trả sách";
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(24, 51, 76);
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblSubtitle
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Location = new Point(24, 59);
        lblSubtitle.Size = new Size(884, 29);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.Text = "Tra cứu sách chưa trả của độc giả; chọn từng cuốn để xác nhận trả.";
        lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // pnlReader
        pnlReader.Name = "pnlReader";
        pnlReader.Location = new Point(24, 99);
        pnlReader.Size = new Size(912, 116);
        pnlReader.TabIndex = 2;
        pnlReader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlReader.BackColor = Color.FromArgb(255, 255, 255);
        // lblFindReader
        lblFindReader.Name = "lblFindReader";
        lblFindReader.Location = new Point(16, 8);
        lblFindReader.Size = new Size(258, 21);
        lblFindReader.TabIndex = 3;
        lblFindReader.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblFindReader.Text = "Tìm độc giả (mã, tên, email)";
        lblFindReader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFindReader.ForeColor = Color.FromArgb(36, 57, 77);
        lblFindReader.TextAlign = ContentAlignment.MiddleLeft;
        // txtReader
        txtReader.Name = "txtReader";
        txtReader.Location = new Point(16, 32);
        txtReader.Size = new Size(255, 30);
        txtReader.TabIndex = 4;
        txtReader.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtReader.BorderStyle = BorderStyle.FixedSingle;
        txtReader.ReadOnly = false;
        txtReader.MaxLength = 100;
        // btnFindReader
        btnFindReader.Name = "btnFindReader";
        btnFindReader.Location = new Point(280, 29);
        btnFindReader.Size = new Size(73, 33);
        btnFindReader.TabIndex = 5;
        btnFindReader.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnFindReader.Text = "Tìm";
        btnFindReader.BackColor = Color.FromArgb(23, 106, 148);
        btnFindReader.ForeColor = Color.White;
        btnFindReader.FlatStyle = FlatStyle.Flat;
        btnFindReader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnFindReader.Cursor = Cursors.Hand;
        btnFindReader.UseVisualStyleBackColor = false;
        btnFindReader.FlatAppearance.BorderSize = 0;
        // lblReader
        lblReader.Name = "lblReader";
        lblReader.Location = new Point(367, 8);
        lblReader.Size = new Size(440, 21);
        lblReader.TabIndex = 6;
        lblReader.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblReader.Text = "Chọn độc giả";
        lblReader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblReader.ForeColor = Color.FromArgb(36, 57, 77);
        lblReader.TextAlign = ContentAlignment.MiddleLeft;
        // cboReader
        cboReader.Name = "cboReader";
        cboReader.Location = new Point(367, 32);
        cboReader.Size = new Size(440, 30);
        cboReader.TabIndex = 7;
        cboReader.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cboReader.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReader.FormattingEnabled = true;
        // lblReaderInfo
        lblReaderInfo.Name = "lblReaderInfo";
        lblReaderInfo.Location = new Point(16, 72);
        lblReaderInfo.Size = new Size(790, 32);
        lblReaderInfo.TabIndex = 8;
        lblReaderInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblReaderInfo.Text = "Chọn độc giả để tải danh sách.";
        lblReaderInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblReaderInfo.ForeColor = Color.FromArgb(83, 107, 126);
        lblReaderInfo.TextAlign = ContentAlignment.MiddleLeft;
        // lblList
        lblList.Name = "lblList";
        lblList.Location = new Point(24, 229);
        lblList.Size = new Size(650, 30);
        lblList.TabIndex = 9;
        lblList.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblList.Text = "Danh sách sách chưa trả";
        lblList.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblList.ForeColor = Color.FromArgb(24, 51, 76);
        lblList.TextAlign = ContentAlignment.MiddleLeft;
        // btnRefresh
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Location = new Point(810, 227);
        btnRefresh.Size = new Size(126, 34);
        btnRefresh.TabIndex = 10;
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Text = "Tải lại";
        btnRefresh.BackColor = Color.FromArgb(83, 107, 126);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.FlatAppearance.BorderSize = 0;
        // grid
        grid.Name = "grid";
        grid.Location = new Point(24, 270);
        grid.Size = new Size(912, 249);
        grid.TabIndex = 11;
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.AutoGenerateColumns = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 30;
        // pnlReturn
        pnlReturn.Name = "pnlReturn";
        pnlReturn.Location = new Point(24, 530);
        pnlReturn.Size = new Size(912, 100);
        pnlReturn.TabIndex = 12;
        pnlReturn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlReturn.BackColor = Color.FromArgb(255, 255, 255);
        // lblCondition
        lblCondition.Name = "lblCondition";
        lblCondition.Location = new Point(16, 8);
        lblCondition.Size = new Size(220, 23);
        lblCondition.TabIndex = 13;
        lblCondition.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCondition.Text = "Tình trạng khi trả";
        lblCondition.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCondition.ForeColor = Color.FromArgb(36, 57, 77);
        lblCondition.TextAlign = ContentAlignment.MiddleLeft;
        // lblNormal
        lblNormal.Name = "lblNormal";
        lblNormal.Location = new Point(16, 35);
        lblNormal.Size = new Size(220, 26);
        lblNormal.TabIndex = 14;
        lblNormal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNormal.Text = "Bình thường";
        lblNormal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblNormal.ForeColor = Color.FromArgb(8, 126, 131);
        lblNormal.TextAlign = ContentAlignment.MiddleLeft;
        // lblNote
        lblNote.Name = "lblNote";
        lblNote.Location = new Point(245, 8);
        lblNote.Size = new Size(400, 78);
        lblNote.TabIndex = 15;
        lblNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblNote.Text = "Chưa xử lý sách hỏng/mất. Tiền phạt phát sinh được hiển thị sau khi trả, không ghi nhận đã thu.";
        lblNote.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblNote.ForeColor = Color.FromArgb(83, 107, 126);
        lblNote.TextAlign = ContentAlignment.MiddleLeft;
        // btnReturn
        btnReturn.Name = "btnReturn";
        btnReturn.Location = new Point(680, 29);
        btnReturn.Size = new Size(200, 39);
        btnReturn.TabIndex = 16;
        btnReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReturn.Text = "Xác nhận trả";
        btnReturn.BackColor = Color.FromArgb(23, 106, 148);
        btnReturn.ForeColor = Color.White;
        btnReturn.FlatStyle = FlatStyle.Flat;
        btnReturn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReturn.Cursor = Cursors.Hand;
        btnReturn.UseVisualStyleBackColor = false;
        btnReturn.FlatAppearance.BorderSize = 0;
        // lblStatus
        lblStatus.Name = "lblStatus";
        lblStatus.Location = new Point(24, 642);
        lblStatus.Size = new Size(910, 27);
        lblStatus.TabIndex = 17;
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Text = "Chọn độc giả và sách cần trả.";
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblStatus.ForeColor = Color.FromArgb(83, 107, 126);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        pnlReader.Controls.Add(lblFindReader);
        pnlReader.Controls.Add(txtReader);
        pnlReader.Controls.Add(btnFindReader);
        pnlReader.Controls.Add(lblReader);
        pnlReader.Controls.Add(cboReader);
        pnlReader.Controls.Add(lblReaderInfo);
        pnlReturn.Controls.Add(lblCondition);
        pnlReturn.Controls.Add(lblNormal);
        pnlReturn.Controls.Add(lblNote);
        pnlReturn.Controls.Add(btnReturn);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(pnlReader);
        Controls.Add(lblList);
        Controls.Add(btnRefresh);
        Controls.Add(grid);
        Controls.Add(pnlReturn);
        Controls.Add(lblStatus);
        btnFindReader.Click += FindReader_Click;
        btnRefresh.Click += Refresh_Click;
        btnReturn.Click += Return_Click;
        Load += Form_Load;
        cboReader.SelectedIndexChanged += Reader_Changed;
        txtReader.KeyDown += Reader_KeyDown;
        grid.SelectionChanged += Grid_SelectionChanged;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(960, 680);
        BackColor = Color.FromArgb(243, 246, 250);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(36, 57, 77);
        Text = "Trả sách";
        Name = "FrmTraSach";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlReader.ResumeLayout(false);
        pnlReader.PerformLayout();
        pnlReturn.ResumeLayout(false);
        pnlReturn.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
