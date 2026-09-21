using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<BenhNhan> BenhNhans { get; set; }
        public DbSet<BacSi> BacSis { get; set; }
        public DbSet<NhanSu> NhanSus { get; set; }
        public DbSet<ChuyenKhoa> ChuyenKhoas { get; set; }
        public DbSet<KhungGio> KhungGios { get; set; }
        public DbSet<LichHen> LichHens { get; set; }
        public DbSet<ThongBao> ThongBaos { get; set; }
        public DbSet<CauHinhHeThong> CauHinhHeThongs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== KHÓA CHÍNH — khai báo tường minh cho cả 9 bảng =====
            modelBuilder.Entity<TaiKhoan>().HasKey(t => t.MaTaiKhoan);
            modelBuilder.Entity<BenhNhan>().HasKey(b => b.MaBenhNhan);
            modelBuilder.Entity<BacSi>().HasKey(b => b.MaBacSi);
            modelBuilder.Entity<NhanSu>().HasKey(n => n.MaNhanSu);
            modelBuilder.Entity<ChuyenKhoa>().HasKey(c => c.MaChuyenKhoa);
            modelBuilder.Entity<KhungGio>().HasKey(k => k.MaKhungGio);
            modelBuilder.Entity<LichHen>().HasKey(l => l.MaLichHen);
            modelBuilder.Entity<ThongBao>().HasKey(t => t.MaThongBao);
            modelBuilder.Entity<CauHinhHeThong>().HasKey(c => c.MaCauHinh);

            // ===== Khớp tên bảng đúng theo Chương 4 =====
            modelBuilder.Entity<TaiKhoan>().ToTable("TAI_KHOAN");
            modelBuilder.Entity<BenhNhan>().ToTable("BENH_NHAN");
            modelBuilder.Entity<BacSi>().ToTable("BAC_SI");
            modelBuilder.Entity<NhanSu>().ToTable("NHAN_SU");
            modelBuilder.Entity<ChuyenKhoa>().ToTable("CHUYEN_KHOA");
            modelBuilder.Entity<KhungGio>().ToTable("KHUNG_GIO");
            modelBuilder.Entity<LichHen>().ToTable("LICH_HEN");
            modelBuilder.Entity<ThongBao>().ToTable("THONG_BAO");
            modelBuilder.Entity<CauHinhHeThong>().ToTable("CAU_HINH_HE_THONG");

            // ===== TAI_KHOAN =====
            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(t => t.TenDangNhap)
                .IsUnique();

            // ===== BENH_NHAN — quan hệ 1-1 với TAI_KHOAN =====
            modelBuilder.Entity<BenhNhan>()
                .HasIndex(b => b.MaTaiKhoan)
                .IsUnique();

            modelBuilder.Entity<BenhNhan>()
                .HasOne(b => b.TaiKhoan)
                .WithOne()
                .HasForeignKey<BenhNhan>(b => b.MaTaiKhoan)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== BAC_SI — quan hệ 1-1 với TAI_KHOAN, N-1 với CHUYEN_KHOA =====
            modelBuilder.Entity<BacSi>()
                .HasIndex(b => b.MaTaiKhoan)
                .IsUnique();

            modelBuilder.Entity<BacSi>()
                .HasOne(b => b.TaiKhoan)
                .WithOne()
                .HasForeignKey<BacSi>(b => b.MaTaiKhoan)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BacSi>()
                .HasOne(b => b.ChuyenKhoa)
                .WithMany()
                .HasForeignKey(b => b.MaChuyenKhoa)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== NHAN_SU — quan hệ 1-1 với TAI_KHOAN =====
            modelBuilder.Entity<NhanSu>()
                .HasIndex(n => n.MaTaiKhoan)
                .IsUnique();

            modelBuilder.Entity<NhanSu>()
                .HasOne(n => n.TaiKhoan)
                .WithOne()
                .HasForeignKey<NhanSu>(n => n.MaTaiKhoan)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NhanSu>()
                .Property(n => n.TrangThaiHoatDong)
                .HasDefaultValue(true);

            // ===== CHUYEN_KHOA =====
            modelBuilder.Entity<ChuyenKhoa>()
                .HasIndex(c => c.TenChuyenKhoa)
                .IsUnique();

            // ===== KHUNG_GIO — N-1 với BAC_SI =====
            modelBuilder.Entity<KhungGio>()
                .HasOne(k => k.BacSi)
                .WithMany()
                .HasForeignKey(k => k.MaBacSi)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KhungGio>()
                .Property(k => k.SoSlotDaDat)
                .HasDefaultValue(0);

            // ===== LICH_HEN — N-1 với BENH_NHAN và KHUNG_GIO =====
            modelBuilder.Entity<LichHen>()
                .HasOne(l => l.BenhNhan)
                .WithMany()
                .HasForeignKey(l => l.MaBenhNhan)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LichHen>()
                .HasOne(l => l.KhungGio)
                .WithMany()
                .HasForeignKey(l => l.MaKhungGio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LichHen>()
                .Property(l => l.TrangThai)
                .HasDefaultValue("DaDatLich");

            // ===== THONG_BAO — N-1 với LICH_HEN =====
            modelBuilder.Entity<ThongBao>()
                .HasOne(t => t.LichHen)
                .WithMany()
                .HasForeignKey(t => t.MaLichHen)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== CAU_HINH_HE_THONG — precision decimal(5,2) =====
            modelBuilder.Entity<CauHinhHeThong>()
                .Property(c => c.NguongCanhBao)
                .HasPrecision(5, 2)
                .HasDefaultValue(80.00m);
        }
    }
}