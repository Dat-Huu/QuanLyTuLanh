using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class DonHangRepository
    {
        private TuLanhDbContext _context;

        public DonHangRepository()
        {
            _context = new TuLanhDbContext();
        }

        public void Them(DonHang donHang)
        {
            try
            {
                _context.DonHangs.Add(donHang);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi tạo đơn hàng: " + ex.Message);
            }
        }
    }
}
