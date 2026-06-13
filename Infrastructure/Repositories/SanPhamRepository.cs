using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SanPhamRepository
    {
        private TuLanhDbContext _context;
        public List<SanPham> LayDanhSachTuLanh()
        {
            using (var context = new TuLanhDbContext())
            {
                return context.SanPhams.ToList();
            }
        }
        public SanPhamRepository()
        {
            _context = new TuLanhDbContext();
        }

        public List<SanPham> LayDanhSach()
        {
            return _context.SanPhams.AsNoTracking().ToList();
        }

        public SanPham TimTheoMa(string maSP)
        {
            return _context.SanPhams.AsNoTracking().FirstOrDefault(s => s.maSanPham == maSP);
        }

        // Kỹ thuật then chốt: Sử dụng SQL raw có kiểm tra số lượng tồn cũ để tránh tranh chấp hàng tồn kho
        public void CapNhatKhoKhiMua(string maSP, int soLuongMoi, int soLuongCu, int trangThaiMoi)
        {
            try
            {
                int soDongThayDoi = _context.Database.ExecuteSqlRaw(
                    @"UPDATE SanPham 
                      SET SoLuongTon = {0}, TrangThaiSanPham = {1}
                      WHERE MaSanPham = {2} AND SoLuongTon = {3}",
                    soLuongMoi, trangThaiMoi, maSP, soLuongCu
                );

                if (soDongThayDoi == 0)
                {
                    throw new Exception("Sản phẩm đang được khách hàng khác thanh toán, vui lòng thao tác lại!");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật kho vật lý: " + ex.Message);
            }
        }
    }
}
