using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class SanPham
    {
        public string maSanPham { get; set; } = null;
        public string tenSanPham { get; set; } = null;
        public string thuongHieu { get; set; } = null;
        public int dungTich { get; set; }
        public string congNghe { get; set; }
        public string mauSac { get; set; }
        public decimal giaBan { get; set; }

        // Private set để ngăn chặn giao diện (UI) tự ý thay đổi số lượng và trạng thái
        public int soLuongTon { get; private set; }
        public TrangThaiSanPham trangThaiSanPham { get; private set; }

        public SanPham() { }

        public SanPham(string maSanPham, string tenSanPham, string thuongHieu, int dungTich,
                       string congNghe, string mauSac, decimal giaBan, int soLuongTon, TrangThaiSanPham trangThai)
        {
            // Các ràng buộc nghiệp vụ (Business Rules)
            if (giaBan < 0) throw new Exception("Giá bán sản phẩm không được âm.");
            if (soLuongTon < 0) throw new Exception("Số lượng tồn kho không được âm.");
            if (dungTich <= 0) throw new Exception("Dung tích phải lớn hơn 0 lít.");

            this.maSanPham = maSanPham;
            this.tenSanPham = tenSanPham;
            this.thuongHieu = thuongHieu;
            this.dungTich = dungTich;
            this.congNghe = congNghe;
            this.mauSac = mauSac;
            this.giaBan = giaBan;
            this.soLuongTon = soLuongTon;
            this.trangThaiSanPham = trangThai;
        }

        // Hàm kiểm tra xem tủ lạnh có thể bán được không
        public bool KiemTraConHang()
        {
            return this.trangThaiSanPham == TrangThaiSanPham.SanSang && this.soLuongTon > 0;
        }

        // Hàm nghiệp vụ: Giảm kho khi có khách mua
        public void GiamKhoKhiMua(int soLuongMua)
        {
            if (!KiemTraConHang())
                throw new Exception("Sản phẩm hiện không sẵn sàng để bán.");

            if (soLuongMua > this.soLuongTon)
                throw new Exception($"Không đủ hàng. Tồn kho hiện tại chỉ còn: {this.soLuongTon}");

            this.soLuongTon -= soLuongMua;

            // Tự động chuyển trạng thái nếu hết hàng
            if (this.soLuongTon == 0)
            {
                this.trangThaiSanPham = TrangThaiSanPham.HetHang;
            }
        }
    }
}
