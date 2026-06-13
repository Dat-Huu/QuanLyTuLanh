using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class TuLanhDbContext : DbContext
    {
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }

        // 1. THÊM MỚI: Khai báo bảng Tài Khoản
        public DbSet<TaiKhoan> TaiKhoans { get; set; }

        public TuLanhDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 2. SỬA LỖI CHUỖI KẾT NỐI: Của bạn lúc nãy bị thiếu chữ "Server=" ở đầu. 
                // Đồng thời tôi đổi tên Database thành QuanLyMuaBanTuLanh_Chuan (khớp với file SQL vừa chạy lúc nãy).
                optionsBuilder.UseSqlServer(@"Server=LAPTOP-IPB6KJBR\SQLMOI;Database=QLMuaBanTuLanh;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- GIỮ NGUYÊN CODE CŨ CỦA BẠN ---
            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("SanPham");
                entity.HasKey(e => e.maSanPham);
                entity.Property(e => e.maSanPham).HasColumnName("MaSanPham");
                entity.Property(e => e.tenSanPham).HasColumnName("TenSanPham");
                entity.Property(e => e.thuongHieu).HasColumnName("ThuongHieu");
                entity.Property(e => e.dungTich).HasColumnName("DungTich");
                entity.Property(e => e.giaBan).HasColumnName("GiaBan");
                entity.Property(e => e.soLuongTon).HasColumnName("SoLuongTon");
                entity.Property(e => e.trangThaiSanPham).HasColumnName("TrangThaiSanPham").HasConversion<int>();
            });

            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.ToTable("DonHang");
                entity.HasKey(e => e.maDonHang);
                entity.Property(e => e.maDonHang).HasColumnName("MaDonHang");
                entity.Property(e => e.ngayDatHang).HasColumnName("NgayDatHang");
                entity.Property(e => e.diaChiGiaoHang).HasColumnName("DiaChiGiaoHang");
                entity.Property(e => e.trangThaiDonHang).HasColumnName("TrangThaiDonHang").HasConversion<int>();
                entity.Property(e => e.maNguoiDungKhachHang).HasColumnName("MaNguoiDungKhachHang");
                entity.Property(e => e.maSanPham).HasColumnName("MaSanPham");
            });

            // --- 3. THÊM MỚI CODE ÁNH XẠ CHO BẢNG TÀI KHOẢN ---
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("TaiKhoan");
                entity.HasKey(e => e.MaNguoiDung); // Khóa chính
                entity.Property(e => e.MaNguoiDung).HasColumnName("MaNguoiDung");
                entity.Property(e => e.MaTaiKhoan).HasColumnName("MaTaiKhoan");
                entity.Property(e => e.TenDangNhap).HasColumnName("TenDangNhap");
                entity.Property(e => e.MatKhau).HasColumnName("MatKhau");
                entity.Property(e => e.TrangThaiTaiKhoan).HasColumnName("TrangThaiTaiKhoan");
            });
        }
    }
}