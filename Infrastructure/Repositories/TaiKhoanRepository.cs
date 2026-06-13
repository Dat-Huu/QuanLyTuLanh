using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class TaiKhoanRepository
    {
        public bool KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            using (var context = new TuLanhDbContext())
            {
                // Câu lệnh LINQ tương đương với: SELECT * FROM TaiKhoan WHERE TenDangNhap = ... AND MatKhau = ...
                var taiKhoan = context.TaiKhoans
                    .FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhau);

                // Nếu tìm thấy (không bị null) và tài khoản chưa bị khóa (TrangThai == 0) thì cho đăng nhập
                if (taiKhoan != null && taiKhoan.TrangThaiTaiKhoan == 0)
                {
                    return true;
                }
                return false;
            }
        }
    }
}
