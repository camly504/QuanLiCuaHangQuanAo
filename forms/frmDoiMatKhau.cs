using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Configuration;
using DocumentFormat.OpenXml.InkML;


namespace QuanLyBanHang.forms
{
    public partial class frmDoiMatKhau : Form
    {
        private string currentUser;
        private frmDangNhap dangNhap;
        private frmMain main;

        public frmDoiMatKhau()
        {
            InitializeComponent();
            frmMain.SetupHelp(this, helpProvider1, "frmDoiMatKhau.mht");

            dangNhap = new frmDangNhap();
            main = new frmMain();
        }

        private void btnThayDoi_Click(object sender, EventArgs e)
        {


            // 1. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtMatKhauCu.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cũ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhauCu.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhauMoi.Focus();
                return;
            }
            if (txtMatKhauMoi.Text != txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtXacNhan.Focus();
                return;
            }
            // 2. Lấy thông tin từ MainForm
            frmMain mainForm = this.MdiParent as frmMain;
            if (mainForm == null)
            {
                MessageBox.Show("Lỗi hệ thống: Không xác định được form chính", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tenDangNhap = mainForm.TenDangNhapHienTai; // Sử dụng property từ frmMain
                                                              // 3. Kiểm tra trong database
            using (var context = new QLBHDbContext()) // Sử dụng using để tự động giải phóng
            {
                var nhanVien = context.NhanVien.FirstOrDefault(nv => nv.TenDangNhap == tenDangNhap);
                if (nhanVien == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin nhân viên", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. Xác thực mật khẩu cũ
                if (!BCrypt.Net.BCrypt.Verify(txtMatKhauCu.Text, nhanVien.MatKhau))
                {
                    MessageBox.Show("Mật khẩu cũ không chính xác", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhauCu.Focus();
                    return;
                }
                // 5. Cập nhật mật khẩu mới
                nhanVien.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhauMoi.Text);
                context.SaveChanges();

                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Restart();
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void picDisplayMoi_Click(object sender, EventArgs e)
        {
            if (txtMatKhauMoi.PasswordChar == '\0')
            {
                picHideMoi.BringToFront();
                txtMatKhauMoi.PasswordChar = '*';
            }
        }

        private void picHideMoi_Click(object sender, EventArgs e)
        {
            if (txtMatKhauMoi.PasswordChar == '*')
            {
                picDisplayMoi.BringToFront();
                txtMatKhauMoi.PasswordChar = '\0';
            }
        }
        private void picDisplayCu_Click(object sender, EventArgs e)
        {
            if (txtMatKhauCu.PasswordChar == '\0')
            {
                picHideCu.BringToFront();
                txtMatKhauCu.PasswordChar = '*';
            }
        }
        private void picHideCu_Click(object sender, EventArgs e)
        {
            if (txtMatKhauCu.PasswordChar == '*')
            {
                picDisplayCu.BringToFront();
                txtMatKhauCu.PasswordChar = '\0';
            }
        }


        private void txtMatKhauMoi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnThayDoi_Click(sender, e);
        }

        private void txtMatKhauCu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnThayDoi_Click(sender, e);
        }

        private void picDisplayXN_Click(object sender, EventArgs e)
        {
            if (txtXacNhan.PasswordChar == '\0')
            {
                picHideXN.BringToFront();
                txtXacNhan.PasswordChar = '*';
            }
        }

        private void picHideXN_Click(object sender, EventArgs e)
        {
            if (txtXacNhan.PasswordChar == '*')
            {
                picDisplayXN.BringToFront();
                txtXacNhan.PasswordChar = '\0';
            }
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
