using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class DonHang
    {
        public string maDonHang { get; set; } = null;
        public DateTime ngayDatHang { get; set; }
        public string diaChiGiaoHang { get; set; } = null;
        public TrangThaiDonHang trangThaiDonHang { get; private set; } // Đóng gói trạng thái
        public string maNguoiDungKhachHang { get; set; } = null;
        public string maSanPham { get; set; } = null;

        public DonHang() { }

        public DonHang(string maDonHang, string diaChiGiaoHang, string maNguoiDungKhachHang, string maSanPham)
        {
            this.maDonHang = maDonHang;
            this.ngayDatHang = DateTime.Now; // Mặc định lấy giờ hệ thống hiện tại
            this.diaChiGiaoHang = diaChiGiaoHang;
            this.trangThaiDonHang = TrangThaiDonHang.ChoXacNhan; // Đơn hàng mới luôn ở trạng thái chờ
            this.maNguoiDungKhachHang = maNguoiDungKhachHang;
            this.maSanPham = maSanPham;
        }

        // Hàm nghiệp vụ: Chuyển đổi trạng thái đơn hàng (Dành cho nhân viên xử lý)
        public void ChuyenTrangThai(TrangThaiDonHang trangThaiMoi)
        {
            // Logic nghiệp vụ: Nếu đơn đã hủy thì không thể chuyển trạng thái khác
            if (this.trangThaiDonHang == TrangThaiDonHang.DaHuy)
            {
                throw new Exception("Không thể thay đổi trạng thái của đơn hàng đã bị hủy.");
            }

            this.trangThaiDonHang = trangThaiMoi;
        }
    }
}
