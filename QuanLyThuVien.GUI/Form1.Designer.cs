namespace QuanLyThuVien.GUI;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlContent = null!;
    private Panel pnlNav = null!;
    private Label lblBrand = null!;
    private Label lblBrandSub = null!;
    private Label lblMenu = null!;
    private Button btnHome = null!;
    private Button btnLoai = null!;
    private Button btnSach = null!;
    private Button btnDocGia = null!;
    private Button btnMuon = null!;
    private Button btnTra = null!;
    private Label lblNote = null!;
    private Label lblNoAuth = null!;
    private Button btnExit = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlContent = new Panel();
        pnlNav = new Panel();
        lblBrand = new Label();
        lblBrandSub = new Label();
        lblMenu = new Label();
        btnHome = new Button();
        btnLoai = new Button();
        btnSach = new Button();
        btnDocGia = new Button();
        btnMuon = new Button();
        btnTra = new Button();
        lblNote = new Label();
        lblNoAuth = new Label();
        btnExit = new Button();
        pnlContent.SuspendLayout();
        pnlNav.SuspendLayout();
        SuspendLayout();
        // pnlContent
        pnlContent.Name = "pnlContent";
        pnlContent.Location = new Point(210, 0);
        pnlContent.Size = new Size(1020, 760);
        pnlContent.TabIndex = 0;
        pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlContent.BackColor = Color.FromArgb(255, 255, 255);
        pnlContent.Dock = DockStyle.Fill;
        // pnlNav
        pnlNav.Name = "pnlNav";
        pnlNav.Location = new Point(0, 0);
        pnlNav.Size = new Size(210, 760);
        pnlNav.TabIndex = 1;
        pnlNav.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlNav.BackColor = Color.FromArgb(24, 51, 76);
        pnlNav.Dock = DockStyle.Left;
        // lblBrand
        lblBrand.Name = "lblBrand";
        lblBrand.Location = new Point(18, 24);
        lblBrand.Size = new Size(180, 36);
        lblBrand.TabIndex = 2;
        lblBrand.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBrand.Text = "THƯ VIỆN";
        lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(255, 255, 255);
        lblBrand.TextAlign = ContentAlignment.MiddleLeft;
        // lblBrandSub
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Location = new Point(20, 65);
        lblBrandSub.Size = new Size(180, 22);
        lblBrandSub.TabIndex = 3;
        lblBrandSub.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBrandSub.Text = "QUẢN LÝ MƯỢN TRẢ";
        lblBrandSub.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblBrandSub.ForeColor = Color.FromArgb(174, 199, 219);
        lblBrandSub.TextAlign = ContentAlignment.MiddleLeft;
        // lblMenu
        lblMenu.Name = "lblMenu";
        lblMenu.Location = new Point(20, 111);
        lblMenu.Size = new Size(178, 25);
        lblMenu.TabIndex = 4;
        lblMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMenu.Text = "CHỨC NĂNG";
        lblMenu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblMenu.ForeColor = Color.FromArgb(174, 199, 219);
        lblMenu.TextAlign = ContentAlignment.MiddleLeft;
        // btnHome
        btnHome.Name = "btnHome";
        btnHome.Location = new Point(13, 147);
        btnHome.Size = new Size(184, 40);
        btnHome.TabIndex = 5;
        btnHome.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnHome.Text = "Trang chủ";
        btnHome.BackColor = Color.FromArgb(24, 51, 76);
        btnHome.ForeColor = Color.White;
        btnHome.FlatStyle = FlatStyle.Flat;
        btnHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnHome.Cursor = Cursors.Hand;
        btnHome.UseVisualStyleBackColor = false;
        btnHome.FlatAppearance.BorderSize = 0;
        btnHome.TextAlign = ContentAlignment.MiddleLeft;
        btnHome.Padding = new Padding(11, 0, 0, 0);
        // btnLoai
        btnLoai.Name = "btnLoai";
        btnLoai.Location = new Point(13, 196);
        btnLoai.Size = new Size(184, 40);
        btnLoai.TabIndex = 6;
        btnLoai.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnLoai.Text = "Loại sách";
        btnLoai.BackColor = Color.FromArgb(24, 51, 76);
        btnLoai.ForeColor = Color.White;
        btnLoai.FlatStyle = FlatStyle.Flat;
        btnLoai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLoai.Cursor = Cursors.Hand;
        btnLoai.UseVisualStyleBackColor = false;
        btnLoai.FlatAppearance.BorderSize = 0;
        btnLoai.TextAlign = ContentAlignment.MiddleLeft;
        btnLoai.Padding = new Padding(11, 0, 0, 0);
        // btnSach
        btnSach.Name = "btnSach";
        btnSach.Location = new Point(13, 245);
        btnSach.Size = new Size(184, 40);
        btnSach.TabIndex = 7;
        btnSach.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnSach.Text = "Quản lý sách";
        btnSach.BackColor = Color.FromArgb(24, 51, 76);
        btnSach.ForeColor = Color.White;
        btnSach.FlatStyle = FlatStyle.Flat;
        btnSach.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSach.Cursor = Cursors.Hand;
        btnSach.UseVisualStyleBackColor = false;
        btnSach.FlatAppearance.BorderSize = 0;
        btnSach.TextAlign = ContentAlignment.MiddleLeft;
        btnSach.Padding = new Padding(11, 0, 0, 0);
        // btnDocGia
        btnDocGia.Name = "btnDocGia";
        btnDocGia.Location = new Point(13, 294);
        btnDocGia.Size = new Size(184, 40);
        btnDocGia.TabIndex = 8;
        btnDocGia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDocGia.Text = "Quản lý độc giả";
        btnDocGia.BackColor = Color.FromArgb(24, 51, 76);
        btnDocGia.ForeColor = Color.White;
        btnDocGia.FlatStyle = FlatStyle.Flat;
        btnDocGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDocGia.Cursor = Cursors.Hand;
        btnDocGia.UseVisualStyleBackColor = false;
        btnDocGia.FlatAppearance.BorderSize = 0;
        btnDocGia.TextAlign = ContentAlignment.MiddleLeft;
        btnDocGia.Padding = new Padding(11, 0, 0, 0);
        // btnMuon
        btnMuon.Name = "btnMuon";
        btnMuon.Location = new Point(13, 343);
        btnMuon.Size = new Size(184, 40);
        btnMuon.TabIndex = 9;
        btnMuon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnMuon.Text = "Mượn sách";
        btnMuon.BackColor = Color.FromArgb(24, 51, 76);
        btnMuon.ForeColor = Color.White;
        btnMuon.FlatStyle = FlatStyle.Flat;
        btnMuon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMuon.Cursor = Cursors.Hand;
        btnMuon.UseVisualStyleBackColor = false;
        btnMuon.FlatAppearance.BorderSize = 0;
        btnMuon.TextAlign = ContentAlignment.MiddleLeft;
        btnMuon.Padding = new Padding(11, 0, 0, 0);
        // btnTra
        btnTra.Name = "btnTra";
        btnTra.Location = new Point(13, 392);
        btnTra.Size = new Size(184, 40);
        btnTra.TabIndex = 10;
        btnTra.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnTra.Text = "Trả sách";
        btnTra.BackColor = Color.FromArgb(24, 51, 76);
        btnTra.ForeColor = Color.White;
        btnTra.FlatStyle = FlatStyle.Flat;
        btnTra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTra.Cursor = Cursors.Hand;
        btnTra.UseVisualStyleBackColor = false;
        btnTra.FlatAppearance.BorderSize = 0;
        btnTra.TextAlign = ContentAlignment.MiddleLeft;
        btnTra.Padding = new Padding(11, 0, 0, 0);
        // lblNote
        lblNote.Name = "lblNote";
        lblNote.Location = new Point(18, 653);
        lblNote.Size = new Size(180, 25);
        lblNote.TabIndex = 11;
        lblNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblNote.Text = "Phiên bản GUI · TV3";
        lblNote.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNote.ForeColor = Color.FromArgb(174, 199, 219);
        lblNote.TextAlign = ContentAlignment.MiddleLeft;
        // lblNoAuth
        lblNoAuth.Name = "lblNoAuth";
        lblNoAuth.Location = new Point(18, 681);
        lblNoAuth.Size = new Size(180, 40);
        lblNoAuth.TabIndex = 12;
        lblNoAuth.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblNoAuth.Text = "Chưa áp dụng phân quyền";
        lblNoAuth.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblNoAuth.ForeColor = Color.FromArgb(174, 199, 219);
        lblNoAuth.TextAlign = ContentAlignment.MiddleLeft;
        // btnExit
        btnExit.Name = "btnExit";
        btnExit.Location = new Point(13, 722);
        btnExit.Size = new Size(184, 30);
        btnExit.TabIndex = 13;
        btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExit.Text = "Thoát ứng dụng";
        btnExit.BackColor = Color.FromArgb(53, 84, 109);
        btnExit.ForeColor = Color.White;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnExit.Cursor = Cursors.Hand;
        btnExit.UseVisualStyleBackColor = false;
        btnExit.FlatAppearance.BorderSize = 0;
        pnlNav.Controls.Add(lblBrand);
        pnlNav.Controls.Add(lblBrandSub);
        pnlNav.Controls.Add(lblMenu);
        pnlNav.Controls.Add(btnHome);
        pnlNav.Controls.Add(btnLoai);
        pnlNav.Controls.Add(btnSach);
        pnlNav.Controls.Add(btnDocGia);
        pnlNav.Controls.Add(btnMuon);
        pnlNav.Controls.Add(btnTra);
        pnlNav.Controls.Add(lblNote);
        pnlNav.Controls.Add(lblNoAuth);
        pnlNav.Controls.Add(btnExit);
        Controls.Add(pnlContent);
        Controls.Add(pnlNav);
        btnHome.Click += Home_Click;
        btnLoai.Click += Loai_Click;
        btnSach.Click += Sach_Click;
        btnDocGia.Click += DocGia_Click;
        btnMuon.Click += Muon_Click;
        btnTra.Click += Tra_Click;
        btnExit.Click += Exit_Click;
        Load += Form1_Load;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1230, 760);
        BackColor = Color.FromArgb(243, 246, 250);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(36, 57, 77);
        Text = "Quản lý thư viện";
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1110, 735);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        pnlNav.ResumeLayout(false);
        pnlNav.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
