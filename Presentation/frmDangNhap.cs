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
    public partial class frmDangNhap : Form
    {
        private Infrastructure.Repositories.TaiKhoanRepository _taiKhoanRepo;
        public frmDangNhap()
        {
            InitializeComponent(); 
            _taiKhoanRepo = new Infrastructure.Repositories.TaiKhoanRepository();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // GỌI XUỐNG DATABASE THẬT ĐỂ KIỂM TRA
                bool ketQua = _taiKhoanRepo.KiemTraDangNhap(tenDangNhap, matKhau);

                if (ketQua)
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FrmDatMuaTuLanh formDatMua = new FrmDatMuaTuLanh();
                    formDatMua.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy formDangKy = new frmDangKy();
            formDangKy.Show();

            // Ẩn màn hình đăng nhập
            this.Hide();
        }
    }
}
