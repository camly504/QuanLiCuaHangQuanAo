namespace QuanLyBanHang.forms
{
    partial class frmDoiMatKhau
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDoiMatKhau));
            picDisplayMoi = new PictureBox();
            picHideMoi = new PictureBox();
            pictureBox1 = new PictureBox();
            btnHuyBo = new Button();
            btnThayDoi = new Button();
            txtMatKhauMoi = new TextBox();
            label3 = new Label();
            txtMatKhauCu = new TextBox();
            label2 = new Label();
            label1 = new Label();
            picDisplayCu = new PictureBox();
            picHideCu = new PictureBox();
            label4 = new Label();
            txtXacNhan = new TextBox();
            picDisplayXN = new PictureBox();
            picHideXN = new PictureBox();
            helpProvider1 = new HelpProvider();
            ((System.ComponentModel.ISupportInitialize)picDisplayMoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHideMoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDisplayCu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHideCu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDisplayXN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHideXN).BeginInit();
            SuspendLayout();
            // 
            // picDisplayMoi
            // 
            picDisplayMoi.Image = (Image)resources.GetObject("picDisplayMoi.Image");
            picDisplayMoi.Location = new Point(458, 215);
            picDisplayMoi.Name = "picDisplayMoi";
            picDisplayMoi.Size = new Size(26, 27);
            picDisplayMoi.SizeMode = PictureBoxSizeMode.StretchImage;
            picDisplayMoi.TabIndex = 19;
            picDisplayMoi.TabStop = false;
            picDisplayMoi.Click += picDisplayMoi_Click;
            // 
            // picHideMoi
            // 
            picHideMoi.Image = (Image)resources.GetObject("picHideMoi.Image");
            picHideMoi.Location = new Point(458, 215);
            picHideMoi.Name = "picHideMoi";
            picHideMoi.Size = new Size(26, 27);
            picHideMoi.SizeMode = PictureBoxSizeMode.StretchImage;
            picHideMoi.TabIndex = 18;
            picHideMoi.TabStop = false;
            picHideMoi.Click += picHideMoi_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(547, 146);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(226, 213);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(325, 339);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(115, 40);
            btnHuyBo.TabIndex = 16;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnThayDoi
            // 
            btnThayDoi.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThayDoi.Location = new Point(152, 339);
            btnThayDoi.Name = "btnThayDoi";
            btnThayDoi.Size = new Size(122, 40);
            btnThayDoi.TabIndex = 15;
            btnThayDoi.Text = "Thay đổi";
            btnThayDoi.UseVisualStyleBackColor = true;
            btnThayDoi.Click += btnThayDoi_Click;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(255, 214);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(197, 27);
            txtMatKhauMoi.TabIndex = 14;
            txtMatKhauMoi.KeyDown += txtMatKhauMoi_KeyDown;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.OldLace;
            label3.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(123, 219);
            label3.Name = "label3";
            label3.Size = new Size(120, 23);
            label3.TabIndex = 13;
            label3.Text = "Mật khẩu mới:";
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Location = new Point(255, 159);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(197, 27);
            txtMatKhauCu.TabIndex = 12;
            txtMatKhauCu.KeyDown += txtMatKhauCu_KeyDown;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.OldLace;
            label2.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(123, 159);
            label2.Name = "label2";
            label2.Size = new Size(108, 23);
            label2.TabIndex = 11;
            label2.Text = "Mật khẩu cũ:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.OldLace;
            label1.Font = new Font("Palatino Linotype", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(137, 106);
            label1.Name = "label1";
            label1.Size = new Size(324, 50);
            label1.TabIndex = 10;
            label1.Text = "ĐỔI MẬT KHẨU";
            // 
            // picDisplayCu
            // 
            picDisplayCu.Image = (Image)resources.GetObject("picDisplayCu.Image");
            picDisplayCu.Location = new Point(458, 159);
            picDisplayCu.Name = "picDisplayCu";
            picDisplayCu.Size = new Size(26, 27);
            picDisplayCu.SizeMode = PictureBoxSizeMode.StretchImage;
            picDisplayCu.TabIndex = 20;
            picDisplayCu.TabStop = false;
            picDisplayCu.Click += picDisplayCu_Click;
            // 
            // picHideCu
            // 
            picHideCu.Image = (Image)resources.GetObject("picHideCu.Image");
            picHideCu.Location = new Point(458, 159);
            picHideCu.Name = "picHideCu";
            picHideCu.Size = new Size(26, 27);
            picHideCu.SizeMode = PictureBoxSizeMode.StretchImage;
            picHideCu.TabIndex = 21;
            picHideCu.TabStop = false;
            picHideCu.Click += picHideCu_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.OldLace;
            label4.Font = new Font("Palatino Linotype", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(123, 285);
            label4.Name = "label4";
            label4.Size = new Size(194, 23);
            label4.TabIndex = 11;
            label4.Text = "Cập nhật mật khẩu mới:";
            // 
            // txtXacNhan
            // 
            txtXacNhan.Location = new Point(312, 285);
            txtXacNhan.Name = "txtXacNhan";
            txtXacNhan.Size = new Size(140, 27);
            txtXacNhan.TabIndex = 12;
            txtXacNhan.KeyDown += txtMatKhauCu_KeyDown;
            // 
            // picDisplayXN
            // 
            picDisplayXN.Image = (Image)resources.GetObject("picDisplayXN.Image");
            picDisplayXN.Location = new Point(458, 286);
            picDisplayXN.Name = "picDisplayXN";
            picDisplayXN.Size = new Size(26, 27);
            picDisplayXN.SizeMode = PictureBoxSizeMode.StretchImage;
            picDisplayXN.TabIndex = 20;
            picDisplayXN.TabStop = false;
            picDisplayXN.Click += picDisplayXN_Click;
            // 
            // picHideXN
            // 
            picHideXN.Image = (Image)resources.GetObject("picHideXN.Image");
            picHideXN.Location = new Point(458, 286);
            picHideXN.Name = "picHideXN";
            picHideXN.Size = new Size(26, 27);
            picHideXN.SizeMode = PictureBoxSizeMode.StretchImage;
            picHideXN.TabIndex = 21;
            picHideXN.TabStop = false;
            picHideXN.Click += picHideXN_Click;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 497);
            Controls.Add(picDisplayXN);
            Controls.Add(picDisplayCu);
            Controls.Add(picHideXN);
            Controls.Add(picHideCu);
            Controls.Add(picDisplayMoi);
            Controls.Add(picHideMoi);
            Controls.Add(pictureBox1);
            Controls.Add(btnHuyBo);
            Controls.Add(btnThayDoi);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(label3);
            Controls.Add(txtXacNhan);
            Controls.Add(label4);
            Controls.Add(txtMatKhauCu);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDoiMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi Mật Khẩu";
            Load += frmDoiMatKhau_Load;
            ((System.ComponentModel.ISupportInitialize)picDisplayMoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHideMoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDisplayCu).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHideCu).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDisplayXN).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHideXN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picDisplayMoi;
        private PictureBox picHideMoi;
        private PictureBox pictureBox1;
        private Button btnHuyBo;
        private Button btnThayDoi;
        public TextBox txtMatKhauMoi;
        private Label label3;
        public TextBox txtMatKhauCu;
        private Label label2;
        private Label label1;
        private PictureBox picHideCu;
        private PictureBox picDisplayCu;
        private Label label4;
        public TextBox txtXacNhan;
        private PictureBox picDisplayXN;
        private PictureBox picHideXN;
        private HelpProvider helpProvider1;
    }
}