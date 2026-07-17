namespace QuanLyBanHang.forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuLoaiSanPham = new ToolStripMenuItem();
            mnuHangSanXuat = new ToolStripMenuItem();
            mnuSanPham = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            mnuHoaDon = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuThongKeSanPham = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            mnuThongTinPhanMem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblLienKet = new ToolStripStatusLabel();
            panel1 = new Panel();
            lblTrangThai = new Label();
            btnDangXuat = new Button();
            btnDoiMatKhau = new Button();
            btnThongKeDoanhThu = new Button();
            btnBaoCaoSanPham = new Button();
            btnHangSanXuat = new Button();
            btnNhanVien = new Button();
            btnKhachHang = new Button();
            btnLoaiSanPham = new Button();
            btnSanPham = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label1 = new Label();
            helpProvider = new HelpProvider();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Palatino Linotype", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuTroGiup });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 3, 0, 3);
            menuStrip1.Size = new Size(1058, 34);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, toolStripSeparator1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(98, 28);
            mnuHeThong.Text = "&Hệ thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Image = (Image)resources.GetObject("mnuDangNhap.Image");
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.ShortcutKeys = Keys.Control | Keys.Alt | Keys.N;
            mnuDangNhap.Size = new Size(283, 28);
            mnuDangNhap.Text = "Đăng &nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Image = (Image)resources.GetObject("mnuDangXuat.Image");
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.ShortcutKeys = Keys.Control | Keys.Alt | Keys.X;
            mnuDangXuat.Size = new Size(283, 28);
            mnuDangXuat.Text = "Đăng &xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Image = (Image)resources.GetObject("mnuDoiMatKhau.Image");
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.ShortcutKeys = Keys.Control | Keys.M;
            mnuDoiMatKhau.Size = new Size(283, 28);
            mnuDoiMatKhau.Text = "Đổi &mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(280, 6);
            // 
            // mnuThoat
            // 
            mnuThoat.Image = (Image)resources.GetObject("mnuThoat.Image");
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(283, 28);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiSanPham, mnuHangSanXuat, mnuSanPham, toolStripSeparator2, mnuKhachHang, mnuNhanVien, toolStripSeparator3, mnuHoaDon });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(90, 28);
            mnuQuanLy.Text = "&Quản lý";
            // 
            // mnuLoaiSanPham
            // 
            mnuLoaiSanPham.Image = (Image)resources.GetObject("mnuLoaiSanPham.Image");
            mnuLoaiSanPham.Name = "mnuLoaiSanPham";
            mnuLoaiSanPham.ShortcutKeys = Keys.Control | Keys.L;
            mnuLoaiSanPham.Size = new Size(275, 28);
            mnuLoaiSanPham.Text = "&Loại sản phẩm";
            mnuLoaiSanPham.Click += mnuLoaiSanPham_Click;
            // 
            // mnuHangSanXuat
            // 
            mnuHangSanXuat.Image = (Image)resources.GetObject("mnuHangSanXuat.Image");
            mnuHangSanXuat.Name = "mnuHangSanXuat";
            mnuHangSanXuat.ShortcutKeys = Keys.Control | Keys.H;
            mnuHangSanXuat.Size = new Size(275, 28);
            mnuHangSanXuat.Text = "&Hãng sản xuất";
            mnuHangSanXuat.Click += mnuHangSanXuat_Click;
            // 
            // mnuSanPham
            // 
            mnuSanPham.Image = (Image)resources.GetObject("mnuSanPham.Image");
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.ShortcutKeys = Keys.Control | Keys.S;
            mnuSanPham.Size = new Size(275, 28);
            mnuSanPham.Text = "&Sản phẩm";
            mnuSanPham.Click += mnuSanPham_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(272, 6);
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Image = (Image)resources.GetObject("mnuKhachHang.Image");
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.ShortcutKeys = Keys.Control | Keys.K;
            mnuKhachHang.Size = new Size(275, 28);
            mnuKhachHang.Text = "&Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Image = (Image)resources.GetObject("mnuNhanVien.Image");
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.ShortcutKeys = Keys.Control | Keys.N;
            mnuNhanVien.Size = new Size(275, 28);
            mnuNhanVien.Text = "&Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(272, 6);
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Image = (Image)resources.GetObject("mnuHoaDon.Image");
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(275, 28);
            mnuHoaDon.Text = "Hó&a đơn bán hàng";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSanPham, mnuThongKeDoanhThu });
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(174, 28);
            mnuBaoCaoThongKe.Text = "&Báo cáo - Thống kê";
            // 
            // mnuThongKeSanPham
            // 
            mnuThongKeSanPham.Image = (Image)resources.GetObject("mnuThongKeSanPham.Image");
            mnuThongKeSanPham.Name = "mnuThongKeSanPham";
            mnuThongKeSanPham.ShortcutKeys = Keys.Shift | Keys.F11;
            mnuThongKeSanPham.Size = new Size(342, 28);
            mnuThongKeSanPham.Text = "Thống kê &sản phẩm";
            mnuThongKeSanPham.Click += mnuThongKeSanPham_Click;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Image = (Image)resources.GetObject("mnuThongKeDoanhThu.Image");
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.ShortcutKeys = Keys.Shift | Keys.F10;
            mnuThongKeDoanhThu.Size = new Size(342, 28);
            mnuThongKeDoanhThu.Text = "Thống kê &doanh thu";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinPhanMem });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(93, 28);
            mnuTroGiup.Text = "&Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(323, 28);
            mnuHuongDanSuDung.Text = "&Hướng dẫn sử dụng";
            mnuHuongDanSuDung.Click += mnuHuongDanSuDung_Click;
            // 
            // mnuThongTinPhanMem
            // 
            mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
            mnuThongTinPhanMem.Size = new Size(323, 28);
            mnuThongTinPhanMem.Text = "&Thông tin phần mềm";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblLienKet });
            statusStrip1.Location = new Point(0, 814);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1058, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(100, 20);
            lblLienKet.Text = "© Khoa CNTT";
            lblLienKet.Click += lblLienKet_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(lblTrangThai);
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(btnDoiMatKhau);
            panel1.Controls.Add(btnThongKeDoanhThu);
            panel1.Controls.Add(btnBaoCaoSanPham);
            panel1.Controls.Add(btnHangSanXuat);
            panel1.Controls.Add(btnNhanVien);
            panel1.Controls.Add(btnKhachHang);
            panel1.Controls.Add(btnLoaiSanPham);
            panel1.Controls.Add(btnSanPham);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 34);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 780);
            panel1.TabIndex = 4;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Palatino Linotype", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = Color.Red;
            lblTrangThai.Location = new Point(5, 739);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(162, 27);
            lblTrangThai.TabIndex = 3;
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // btnDangXuat
            // 
            btnDangXuat.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.Image = (Image)resources.GetObject("btnDangXuat.Image");
            btnDangXuat.Location = new Point(0, 660);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(274, 53);
            btnDangXuat.TabIndex = 2;
            btnDangXuat.Text = "Đăng Xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleRight;
            btnDangXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnDoiMatKhau
            // 
            btnDoiMatKhau.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoiMatKhau.Image = (Image)resources.GetObject("btnDoiMatKhau.Image");
            btnDoiMatKhau.Location = new Point(0, 596);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(274, 53);
            btnDoiMatKhau.TabIndex = 2;
            btnDoiMatKhau.Text = "Đổi Mật Khẩu";
            btnDoiMatKhau.TextAlign = ContentAlignment.MiddleRight;
            btnDoiMatKhau.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDoiMatKhau.UseVisualStyleBackColor = true;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            // 
            // btnThongKeDoanhThu
            // 
            btnThongKeDoanhThu.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKeDoanhThu.Image = (Image)resources.GetObject("btnThongKeDoanhThu.Image");
            btnThongKeDoanhThu.Location = new Point(0, 533);
            btnThongKeDoanhThu.Name = "btnThongKeDoanhThu";
            btnThongKeDoanhThu.Size = new Size(274, 53);
            btnThongKeDoanhThu.TabIndex = 2;
            btnThongKeDoanhThu.Text = "Thống Kê";
            btnThongKeDoanhThu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThongKeDoanhThu.UseVisualStyleBackColor = true;
            btnThongKeDoanhThu.Click += btnThongKeDoanhThu_Click;
            // 
            // btnBaoCaoSanPham
            // 
            btnBaoCaoSanPham.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBaoCaoSanPham.Image = (Image)resources.GetObject("btnBaoCaoSanPham.Image");
            btnBaoCaoSanPham.Location = new Point(0, 473);
            btnBaoCaoSanPham.Name = "btnBaoCaoSanPham";
            btnBaoCaoSanPham.Size = new Size(274, 53);
            btnBaoCaoSanPham.TabIndex = 2;
            btnBaoCaoSanPham.Text = "Báo Cáo";
            btnBaoCaoSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBaoCaoSanPham.UseVisualStyleBackColor = true;
            btnBaoCaoSanPham.Click += btnBaoCaoSanPham_Click;
            // 
            // btnHangSanXuat
            // 
            btnHangSanXuat.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHangSanXuat.Image = (Image)resources.GetObject("btnHangSanXuat.Image");
            btnHangSanXuat.Location = new Point(0, 412);
            btnHangSanXuat.Name = "btnHangSanXuat";
            btnHangSanXuat.Size = new Size(274, 53);
            btnHangSanXuat.TabIndex = 2;
            btnHangSanXuat.Text = "Hãng Sản Xuất";
            btnHangSanXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHangSanXuat.UseVisualStyleBackColor = true;
            btnHangSanXuat.Click += btnHangSanXuat_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhanVien.Image = (Image)resources.GetObject("btnNhanVien.Image");
            btnNhanVien.Location = new Point(0, 349);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(274, 53);
            btnNhanVien.TabIndex = 2;
            btnNhanVien.Text = "Nhân Viên";
            btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKhachHang.Image = (Image)resources.GetObject("btnKhachHang.Image");
            btnKhachHang.Location = new Point(0, 289);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(274, 53);
            btnKhachHang.TabIndex = 2;
            btnKhachHang.Text = "Khách Hàng";
            btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnLoaiSanPham
            // 
            btnLoaiSanPham.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoaiSanPham.Image = (Image)resources.GetObject("btnLoaiSanPham.Image");
            btnLoaiSanPham.Location = new Point(0, 228);
            btnLoaiSanPham.Name = "btnLoaiSanPham";
            btnLoaiSanPham.Size = new Size(274, 53);
            btnLoaiSanPham.TabIndex = 2;
            btnLoaiSanPham.Text = "Loại Sản Phẩm";
            btnLoaiSanPham.TextAlign = ContentAlignment.MiddleRight;
            btnLoaiSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLoaiSanPham.UseVisualStyleBackColor = true;
            btnLoaiSanPham.Click += btnLoaiSanPham_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSanPham.Image = (Image)resources.GetObject("btnSanPham.Image");
            btnSanPham.Location = new Point(0, 169);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(274, 53);
            btnSanPham.TabIndex = 1;
            btnSanPham.Text = "Sản Phẩm";
            btnSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(294, 163);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SkyBlue;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(294, 34);
            panel2.Name = "panel2";
            panel2.Size = new Size(764, 107);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Palatino Linotype", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(764, 107);
            label1.TabIndex = 0;
            label1.Text = "PHẦN MỀM QUẢN LÝ CỬA HÀNG BÁN QUẦN ÁO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1058, 840);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMain";
            Text = "Quản lý bán hàng";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            KeyDown += frmMain_KeyDown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private StatusStrip statusStrip1;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuLoaiSanPham;
        private ToolStripMenuItem mnuHangSanXuat;
        private ToolStripMenuItem mnuSanPham;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuThongKeSanPham;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripMenuItem mnuThongTinPhanMem;
        private ToolStripStatusLabel lblLienKet;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label1;
        private Button btnSanPham;
        private Button btnLoaiSanPham;
        private Button btnDangXuat;
        private Button btnNhanVien;
        private Button btnKhachHang;
        private Button btnThongKeDoanhThu;
        private Button btnBaoCaoSanPham;
        private Button btnHangSanXuat;
        private Button btnDoiMatKhau;
        private Label lblTrangThai;
        private HelpProvider helpProvider;
    }
}