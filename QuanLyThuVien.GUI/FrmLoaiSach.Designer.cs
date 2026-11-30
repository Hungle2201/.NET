namespace QuanLyThuVien.GUI;

partial class FrmLoaiSach
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlEditor = null!;
    private Label lbl_txtMa = null!;
    private TextBox txtMa = null!;
    private Label lbl_txtTen = null!;
    private TextBox txtTen = null!;
    private Label lbl_numPhat = null!;
    private NumericUpDown numPhat = null!;
    private Button btnNew = null!;
    private Button btnSave = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
    private Label lblList = null!;
    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private DataGridView grid = null!;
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
        pnlEditor = new Panel();
        lbl_txtMa = new Label();
        txtMa = new TextBox();
        lbl_txtTen = new Label();
        txtTen = new TextBox();
        lbl_numPhat = new Label();
        numPhat = new NumericUpDown();
        btnNew = new Button();
        btnSave = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        lblList = new Label();
        txtSearch = new TextBox();
        btnSearch = new Button();
        grid = new DataGridView();
        lblStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)numPhat).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlEditor.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(22, 15);
        lblTitle.Size = new Size(890, 40);
        lblTitle.TabIndex = 0;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Text = "Quản lý loại sách";
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(24, 51, 76);
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // lblSubtitle
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Location = new Point(24, 59);
        lblSubtitle.Size = new Size(884, 29);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.Text = "Quản lý thể loại và đơn giá phạt mỗi ngày quá hạn.";
        lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(83, 107, 126);
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // pnlEditor
        pnlEditor.Name = "pnlEditor";
        pnlEditor.Location = new Point(24, 101);
        pnlEditor.Size = new Size(912, 145);
        pnlEditor.TabIndex = 2;
        pnlEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlEditor.BackColor = Color.FromArgb(255, 255, 255);
        // lbl_txtMa
        lbl_txtMa.Name = "lbl_txtMa";
        lbl_txtMa.Location = new Point(16, 12);
        lbl_txtMa.Size = new Size(100, 21);
        lbl_txtMa.TabIndex = 3;
        lbl_txtMa.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lbl_txtMa.Text = "Mã loại";
        lbl_txtMa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lbl_txtMa.ForeColor = Color.FromArgb(36, 57, 77);
        lbl_txtMa.TextAlign = ContentAlignment.MiddleLeft;
        // txtMa
        txtMa.Name = "txtMa";
        txtMa.Location = new Point(16, 35);
        txtMa.Size = new Size(100, 30);
        txtMa.TabIndex = 4;
        txtMa.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtMa.BorderStyle = BorderStyle.FixedSingle;
        txtMa.ReadOnly = true;
        // lbl_txtTen
        lbl_txtTen.Name = "lbl_txtTen";
        lbl_txtTen.Location = new Point(130, 12);
        lbl_txtTen.Size = new Size(320, 21);
        lbl_txtTen.TabIndex = 5;
        lbl_txtTen.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lbl_txtTen.Text = "Tên loại sách";
        lbl_txtTen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lbl_txtTen.ForeColor = Color.FromArgb(36, 57, 77);
        lbl_txtTen.TextAlign = ContentAlignment.MiddleLeft;
        // txtTen
        txtTen.Name = "txtTen";
        txtTen.Location = new Point(130, 35);
        txtTen.Size = new Size(320, 30);
        txtTen.TabIndex = 6;
        txtTen.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtTen.BorderStyle = BorderStyle.FixedSingle;
        txtTen.ReadOnly = false;
        txtTen.MaxLength = 100;
        // lbl_numPhat
        lbl_numPhat.Name = "lbl_numPhat";
        lbl_numPhat.Location = new Point(464, 12);
        lbl_numPhat.Size = new Size(212, 21);
        lbl_numPhat.TabIndex = 7;
        lbl_numPhat.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lbl_numPhat.Text = "Phạt/ngày (đ)";
        lbl_numPhat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lbl_numPhat.ForeColor = Color.FromArgb(36, 57, 77);
        lbl_numPhat.TextAlign = ContentAlignment.MiddleLeft;
        // numPhat
        numPhat.Name = "numPhat";
        numPhat.Location = new Point(464, 35);
        numPhat.Size = new Size(212, 30);
        numPhat.TabIndex = 8;
        numPhat.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        numPhat.Maximum = 999999999999999999M;
        numPhat.ThousandsSeparator = true;
        numPhat.TextAlign = HorizontalAlignment.Right;
        // btnNew
        btnNew.Name = "btnNew";
        btnNew.Location = new Point(16, 89);
        btnNew.Size = new Size(108, 35);
        btnNew.TabIndex = 9;
        btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnNew.Text = "Nhập mới";
        btnNew.BackColor = Color.FromArgb(8, 126, 131);
        btnNew.ForeColor = Color.White;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnNew.Cursor = Cursors.Hand;
        btnNew.UseVisualStyleBackColor = false;
        btnNew.FlatAppearance.BorderSize = 0;
        // btnSave
        btnSave.Name = "btnSave";
        btnSave.Location = new Point(135, 89);
        btnSave.Size = new Size(108, 35);
        btnSave.TabIndex = 10;
        btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnSave.Text = "Thêm loại";
        btnSave.BackColor = Color.FromArgb(23, 106, 148);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Cursor = Cursors.Hand;
        btnSave.UseVisualStyleBackColor = false;
        btnSave.FlatAppearance.BorderSize = 0;
        // btnDelete
        btnDelete.Name = "btnDelete";
        btnDelete.Location = new Point(254, 89);
        btnDelete.Size = new Size(108, 35);
        btnDelete.TabIndex = 11;
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDelete.Text = "Xóa";
        btnDelete.BackColor = Color.FromArgb(161, 44, 60);
        btnDelete.ForeColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.FlatAppearance.BorderSize = 0;
        // btnRefresh
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Location = new Point(373, 89);
        btnRefresh.Size = new Size(108, 35);
        btnRefresh.TabIndex = 12;
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRefresh.Text = "Làm mới";
        btnRefresh.BackColor = Color.FromArgb(83, 107, 126);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.FlatAppearance.BorderSize = 0;
        // lblList
        lblList.Name = "lblList";
        lblList.Location = new Point(24, 259);
        lblList.Size = new Size(500, 30);
        lblList.TabIndex = 13;
        lblList.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblList.Text = "Danh sách loại sách";
        lblList.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblList.ForeColor = Color.FromArgb(24, 51, 76);
        lblList.TextAlign = ContentAlignment.MiddleLeft;
        // txtSearch
        txtSearch.Name = "txtSearch";
        txtSearch.Location = new Point(24, 298);
        txtSearch.Size = new Size(300, 30);
        txtSearch.TabIndex = 14;
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.ReadOnly = false;
        txtSearch.MaxLength = 100;
        // btnSearch
        btnSearch.Name = "btnSearch";
        btnSearch.Location = new Point(335, 295);
        btnSearch.Size = new Size(108, 34);
        btnSearch.TabIndex = 15;
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnSearch.Text = "Tìm kiếm";
        btnSearch.BackColor = Color.FromArgb(23, 106, 148);
        btnSearch.ForeColor = Color.White;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.FlatAppearance.BorderSize = 0;
        // grid
        grid.Name = "grid";
        grid.Location = new Point(24, 344);
        grid.Size = new Size(912, 286);
        grid.TabIndex = 16;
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
        // lblStatus
        lblStatus.Name = "lblStatus";
        lblStatus.Location = new Point(24, 642);
        lblStatus.Size = new Size(910, 27);
        lblStatus.TabIndex = 17;
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Text = "Chọn một dòng để sửa hoặc xóa.";
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblStatus.ForeColor = Color.FromArgb(83, 107, 126);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        pnlEditor.Controls.Add(lbl_txtMa);
        pnlEditor.Controls.Add(txtMa);
        pnlEditor.Controls.Add(lbl_txtTen);
        pnlEditor.Controls.Add(txtTen);
        pnlEditor.Controls.Add(lbl_numPhat);
        pnlEditor.Controls.Add(numPhat);
        pnlEditor.Controls.Add(btnNew);
        pnlEditor.Controls.Add(btnSave);
        pnlEditor.Controls.Add(btnDelete);
        pnlEditor.Controls.Add(btnRefresh);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(pnlEditor);
        Controls.Add(lblList);
        Controls.Add(txtSearch);
        Controls.Add(btnSearch);
        Controls.Add(grid);
        Controls.Add(lblStatus);
        btnNew.Click += New_Click;
        btnSave.Click += Save_Click;
        btnDelete.Click += Delete_Click;
        btnRefresh.Click += Refresh_Click;
        btnSearch.Click += Search_Click;
        Load += Form_Load;
        grid.SelectionChanged += Grid_SelectionChanged;
        txtSearch.KeyDown += Search_KeyDown;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(960, 680);
        BackColor = Color.FromArgb(243, 246, 250);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(36, 57, 77);
        Text = "Loại sách";
        Name = "FrmLoaiSach";
        ((System.ComponentModel.ISupportInitialize)numPhat).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlEditor.ResumeLayout(false);
        pnlEditor.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
