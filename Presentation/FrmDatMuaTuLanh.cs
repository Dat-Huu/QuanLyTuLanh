using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmDatMuaTuLanh : Form
    {
        private Infrastructure.Repositories.SanPhamRepository _sanPhamRepo;
        public FrmDatMuaTuLanh()
        {
            InitializeComponent();
            _sanPhamRepo = new SanPhamRepository();
        }

        private void dvgDanhSachTu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmDatMuaTuLanh_Load(object sender, EventArgs e)
        {
            LoadDanhSachSanPham();
        }
        private void LoadDanhSachSanPham()
        {
            var danhSach = _sanPhamRepo.LayDanhSachTuLanh();
            dgvDanhSachTu.DataSource = danhSach;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            var danhSach = _sanPhamRepo.LayDanhSachTuLanh();

            // Lọc danh sách theo tên hoặc thương hiệu
            var ketQua = danhSach.Where(sp =>
                sp.tenSanPham.ToLower().Contains(tuKhoa) ||
                sp.thuongHieu.ToLower().Contains(tuKhoa)).ToList();

            dgvDanhSachTu.DataSource = ketQua;
        }

        private void btnMua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachTu.SelectedRows.Count > 0)
            {
                // Lấy thông tin tủ lạnh được chọn
                var selectedRow = dgvDanhSachTu.SelectedRows[0];
                string maSP = selectedRow.Cells["maSanPham"].Value.ToString();
                string tenSP = selectedRow.Cells["tenSanPham"].Value.ToString();

                DialogResult result = MessageBox.Show($"Bạn có muốn đặt mua {tenSP} không?",
                                      "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Ở đây sau này bạn sẽ gọi DatMuaSanPhamUseCase
                    MessageBox.Show($"Đã gửi đơn hàng cho {tenSP}!", "Thành công");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một tủ lạnh trong bảng!", "Thông báo");
            }
        }
    }
}
