using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Infrastructure.Repositories;

namespace QuanLyTuLanh.Services
{
    public class DatMuaSanPhamUseCase
    {
        private SanPhamRepository _sanPhamRepository;
        private DonHangRepository _donHangRepository;

        public DatMuaSanPhamUseCase()
        {
            _sanPhamRepository = new SanPhamRepository();
            _donHangRepository = new DonHangRepository();
        }

        // Hàm hỗ trợ giao diện kiểm tra xem có nên bật nút "Mua ngay" hay không
        public bool KiemTraHangDatMua(string maSP)
        {
            SanPham sp = _sanPhamRepository.TimTheoMa(maSP);
            if (sp != null)
            {
                return sp.KiemTraConHang();
            }
            return false;
        }

        // Hàm XỬ LÝ CHÍNH khi khách hàng bấm nút Mua
        public void XuLyDatMua(string maSP, string maKhachHang, string diaChiGiao, int soLuongMua)
        {
            // 1. Lấy dữ liệu từ CSDL thông qua Repo
            SanPham sp = _sanPhamRepository.TimTheoMa(maSP);
            if (sp == null) throw new Exception("Sản phẩm không tồn tại trên hệ thống.");

            // 2. Lưu lại số lượng tồn kho cũ để đối chiếu chống tranh chấp
            int soLuongTonCu = sp.soLuongTon;

            // 3. Gọi logic nghiệp vụ cốt lõi từ tầng Domain (đã đóng gói)
            sp.GiamKhoKhiMua(soLuongMua);

            // 4. Cập nhật số lượng mới xuống Database (Sử dụng SQL Raw của Repo để an toàn)
            _sanPhamRepository.CapNhatKhoKhiMua(sp.maSanPham, sp.soLuongTon, soLuongTonCu, (int)sp.trangThaiSanPham);

            // 5. Tạo đơn hàng mới với mã ID tự động sinh không trùng lặp (dùng Guid)
            string maDonMoi = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            DonHang donHang = new DonHang(maDonMoi, diaChiGiao, maKhachHang, sp.maSanPham);

            // 6. Lưu biên lai đơn hàng vào cơ sở dữ liệu
            _donHangRepository.Them(donHang);
        }
    }
}
