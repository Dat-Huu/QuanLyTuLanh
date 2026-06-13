using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaiKhoan
    {
        public string MaNguoiDung { get; set; }
        public string MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int TrangThaiTaiKhoan { get; set; }
    }
}
