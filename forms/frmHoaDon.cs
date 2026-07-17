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
using ClosedXML.Excel;
using QuanLyBanHang.Reports;
namespace QuanLyBanHang.forms
{


    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;


            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();

            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.DonGiaBan * r.SoLuongBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            using (
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Title = "Xuất File Exel",
                    Filter = "File Excel|*xls;*.xlsx",
                    FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx"
                })
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook wb = new XLWorkbook())
                        {
                            DataTable tableHoaDon = new DataTable();
                            tableHoaDon.Columns.Add("ID");
                            tableHoaDon.Columns.Add("NgayLap");
                            tableHoaDon.Columns.Add("NhanVien");
                            tableHoaDon.Columns.Add("KhachHang");
                            tableHoaDon.Columns.Add("GhiChu");
                            tableHoaDon.Columns.Add("TongTien");

                            var hoaDons = context.HoaDon.Select(hd => new
                            {
                                hd.ID,
                                hd.NgayLap,
                                NhanVien = hd.NhanVien.HoVaTen,
                                KhachHang = hd.KhachHang.HoVaTen,
                                hd.GhiChuHoaDon,
                                TongTien = hd.HoaDon_ChiTiet.Sum(ct => ct.DonGiaBan * ct.SoLuongBan)
                            }).ToList();

                            foreach (var hd in hoaDons)
                            {
                                tableHoaDon.Rows.Add(hd.ID, hd.NgayLap, hd.NhanVien, hd.KhachHang, hd.GhiChuHoaDon, hd.TongTien);
                            }

                            var sheet = wb.Worksheets.Add(tableHoaDon, "HoaDon");
                            sheet.Columns().AdjustToContents();

                            // Chi tiết Hoá Đơn
                            DataTable tableChiTiet = new DataTable();
                            tableChiTiet.Columns.Add("HoaDonID");
                            tableChiTiet.Columns.Add("SanPham");
                            tableChiTiet.Columns.Add("SoLuong");
                            tableChiTiet.Columns.Add("DonGia");
                            tableChiTiet.Columns.Add("ThanhTien");

                            var chiTietHds = context.HoaDon_ChiTiet.Select(ct => new
                            {
                                HoaDonID = Convert.ToInt32(ct.HoaDonID),  // Chuyển đổi kiểu dữ liệu
                                SanPham = ct.SanPham.TenSanPham,
                                SoLuongBan = Convert.ToInt32(ct.SoLuongBan), // Ép kiểu nếu cần
                                DonGiaBan = Convert.ToInt32(ct.DonGiaBan), // Đảm bảo kiểu số thực
                                ThanhTien = Convert.ToInt32(ct.SoLuongBan) * Convert.ToInt32(ct.DonGiaBan)
                            }).ToList();


                            foreach (var ct in chiTietHds)
                            {
                                tableChiTiet.Rows.Add(ct.HoaDonID, ct.SanPham, ct.SoLuongBan, ct.DonGiaBan, ct.ThanhTien);
                            }

                            var wsChiTiet = wb.Worksheets.Add(tableChiTiet, "HoaDon_ChiTiet");
                            wsChiTiet.Columns().AdjustToContents();

                            wb.SaveAs(saveFileDialog.FileName);
                            MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thoát ứng dung?", "Thoát", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Lấy ID của hóa đơn đang chọn
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedId = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

            // Xác nhận với người dùng
            var kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa hóa đơn này và tất cả chi tiết liên quan?",
                "Xác nhận xóa",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (kq != DialogResult.Yes)
                return;

            // Tìm hóa đơn và xóa
            var hoaDon = context.HoaDon.Find(selectedId);
            if (hoaDon != null)
            {
                // Xóa chi tiết trước
                var chiTiets = context.HoaDon_ChiTiet
                                      .Where(ct => ct.HoaDonID == selectedId)
                                      .ToList();
                if (chiTiets.Any())
                    context.HoaDon_ChiTiet.RemoveRange(chiTiets);

                // Xóa hóa đơn
                context.HoaDon.Remove(hoaDon);
                context.SaveChanges();

                MessageBox.Show("Xóa hóa đơn thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Làm mới lại DataGridView
                frmHoaDon_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Không tìm thấy hóa đơn để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim().ToLower();
            var sp = context.HoaDon
            .Where(r => r.KhachHang.HoVaTen.Contains(tuKhoa))
            .Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.DonGiaBan * r.SoLuongBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            dataGridView.DataSource = bindingSource;
        }

        private void btnHienAll_Click(object sender, EventArgs e)
        {
            frmHoaDon_Load(sender, e);
        }

        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
            }
        }
    }

}
