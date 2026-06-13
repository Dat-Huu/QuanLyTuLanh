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
    public partial class frmDangKy : Form
    {
        public frmDangKy()
        {
            InitializeComponent();
        }

        private void btnDK_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDN.Text.Trim();
            string matKhau = txtMK.Text.Trim();
            string hoTen = txtHoVaTen.Text.Trim();
            string soDienThoai = txtSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();


            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // --- ĐOẠN NÀY LÀ MOCK (GIẢ LẬP) ĐỂ TEST ---
                // Sau này sẽ thay bằng: _taiKhoanUseCase.DangKyTaiKhoan(tenDangNhap, matKhau, hoTen, soDienThoai, diaChi);

                MessageBox.Show("Đăng ký tài khoản thành công! Vui lòng đăng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


                frmDangNhap formDangNhap = new frmDangNhap();
                formDangNhap.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDangNhap formDangNhap = new frmDangNhap();
            formDangNhap.Show();
            this.Hide(); // Ẩn màn hình đăng ký hiện tại
        }
    }
}
