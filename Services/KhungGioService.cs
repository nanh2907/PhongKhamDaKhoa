using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Services
{
    public class KhungGioService
    {
        private readonly ApplicationDbContext _context;

        public KhungGioService(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // 1. LẤY DANH SÁCH BÁC SĨ
        // =====================================================
        public List<BacSi> GetDanhSachBacSi()
        {
            return _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .OrderBy(b => b.HoTen)
                .ToList();
        }


        // =====================================================
        // 2. LẤY DANH SÁCH KHUNG GIỜ
        // =====================================================
        public List<KhungGio> GetKhungGios(
            int maBacSi,
            DateOnly? ngayKham = null)
        {
            var query = _context.KhungGios
                .Include(k => k.BacSi)
                    .ThenInclude(b => b.ChuyenKhoa)
                .Where(k => k.MaBacSi == maBacSi);

            if (ngayKham.HasValue)
            {
                query = query.Where(
                    k => k.NgayKham == ngayKham.Value);
            }

            return query
                .OrderBy(k => k.NgayKham)
                .ThenBy(k => k.GioBatDau)
                .ToList();
        }


        // =====================================================
        // 3. THÊM KHUNG GIỜ
        // =====================================================
        public (bool Success, string Message) ThemKhungGio(
            int maBacSi,
            DateOnly ngayKham,
            TimeOnly gioBatDau,
            TimeOnly gioKetThuc,
            int soSlotToiDa)
        {
            // -------------------------------------------------
            // Kiểm tra bác sĩ
            // -------------------------------------------------
            var bacSi = _context.BacSis
                .FirstOrDefault(b => b.MaBacSi == maBacSi);

            if (bacSi == null)
            {
                return (
                    false,
                    "Không tìm thấy bác sĩ."
                );
            }


            // -------------------------------------------------
            // Kiểm tra ngày khám
            // -------------------------------------------------
            if (ngayKham < DateOnly.FromDateTime(DateTime.Today))
            {
                return (
                    false,
                    "Ngày khám không được nhỏ hơn ngày hiện tại."
                );
            }


            // -------------------------------------------------
            // Kiểm tra giờ
            // -------------------------------------------------
            if (gioKetThuc <= gioBatDau)
            {
                return (
                    false,
                    "Giờ kết thúc phải lớn hơn giờ bắt đầu."
                );
            }


            // -------------------------------------------------
            // Kiểm tra số slot
            // -------------------------------------------------
            if (soSlotToiDa <= 0)
            {
                return (
                    false,
                    "Số slot tối đa phải lớn hơn 0."
                );
            }


            // -------------------------------------------------
            // Kiểm tra trùng khung giờ
            //
            // Khung A: 08:00 - 08:30
            //
            // Không được thêm:
            // 08:15 - 08:45
            // 08:00 - 09:00
            // 07:30 - 08:10
            //
            // Nhưng được:
            // 08:30 - 09:00
            // -------------------------------------------------
            bool biTrung = _context.KhungGios.Any(k =>
                k.MaBacSi == maBacSi &&
                k.NgayKham == ngayKham &&
                gioBatDau < k.GioKetThuc &&
                gioKetThuc > k.GioBatDau
            );

            if (biTrung)
            {
                return (
                    false,
                    "Khung giờ bị trùng với khung giờ đã tồn tại."
                );
            }


            // -------------------------------------------------
            // Tạo khung giờ
            // -------------------------------------------------
            var khungGio = new KhungGio
            {
                MaBacSi = maBacSi,
                NgayKham = ngayKham,
                GioBatDau = gioBatDau,
                GioKetThuc = gioKetThuc,
                SoSlotToiDa = soSlotToiDa,

                // Khi tạo mới luôn bắt đầu từ 0
                SoSlotDaDat = 0
            };

            _context.KhungGios.Add(khungGio);

            _context.SaveChanges();

            return (
                true,
                "Thêm khung giờ thành công."
            );
        }


        // =====================================================
        // 4. SỬA KHUNG GIỜ
        // =====================================================
        public (bool Success, string Message) SuaKhungGio(
            int maKhungGio,
            TimeOnly gioBatDau,
            TimeOnly gioKetThuc,
            int soSlotToiDa)
        {
            var khungGio = _context.KhungGios
                .FirstOrDefault(k =>
                    k.MaKhungGio == maKhungGio);

            if (khungGio == null)
            {
                return (
                    false,
                    "Không tìm thấy khung giờ."
                );
            }


            // -------------------------------------------------
            // Không cho sửa giờ nếu khung giờ đã có người đặt
            // -------------------------------------------------
            if (khungGio.SoSlotDaDat > 0)
            {
                return (
                    false,
                    "Khung giờ đã có lịch hẹn nên không thể thay đổi giờ."
                );
            }


            // -------------------------------------------------
            // Kiểm tra giờ
            // -------------------------------------------------
            if (gioKetThuc <= gioBatDau)
            {
                return (
                    false,
                    "Giờ kết thúc phải lớn hơn giờ bắt đầu."
                );
            }


            // -------------------------------------------------
            // Kiểm tra slot
            // -------------------------------------------------
            if (soSlotToiDa <= 0)
            {
                return (
                    false,
                    "Số slot tối đa phải lớn hơn 0."
                );
            }


            // -------------------------------------------------
            // Kiểm tra trùng với khung giờ khác
            // -------------------------------------------------
            bool biTrung = _context.KhungGios.Any(k =>
                k.MaKhungGio != maKhungGio &&
                k.MaBacSi == khungGio.MaBacSi &&
                k.NgayKham == khungGio.NgayKham &&
                gioBatDau < k.GioKetThuc &&
                gioKetThuc > k.GioBatDau
            );

            if (biTrung)
            {
                return (
                    false,
                    "Khung giờ bị trùng với khung giờ khác."
                );
            }


            khungGio.GioBatDau = gioBatDau;
            khungGio.GioKetThuc = gioKetThuc;
            khungGio.SoSlotToiDa = soSlotToiDa;

            _context.SaveChanges();

            return (
                true,
                "Cập nhật khung giờ thành công."
            );
        }


        // =====================================================
        // 5. XÓA KHUNG GIỜ
        // =====================================================
        public (bool Success, string Message) XoaKhungGio(
            int maKhungGio)
        {
            var khungGio = _context.KhungGios
                .FirstOrDefault(k =>
                    k.MaKhungGio == maKhungGio);

            if (khungGio == null)
            {
                return (
                    false,
                    "Không tìm thấy khung giờ."
                );
            }


            // -------------------------------------------------
            // Kiểm tra lịch hẹn
            // -------------------------------------------------
            bool coLichHen = _context.LichHens
                .Any(l => l.MaKhungGio == maKhungGio);

            if (coLichHen)
            {
                return (
                    false,
                    "Không thể xóa khung giờ vì đã có lịch hẹn."
                );
            }


            _context.KhungGios.Remove(khungGio);

            _context.SaveChanges();

            return (
                true,
                "Xóa khung giờ thành công."
            );
        }


        // =====================================================
        // 6. LẤY DANH SÁCH KHUNG GIỜ CẢNH BÁO
        // =====================================================
        public List<KhungGio> GetKhungGioCanhBao()
        {
            // Lấy cấu hình hệ thống
            var cauHinh =
                _context.CauHinhHeThongs
                    .FirstOrDefault();

            // Nếu chưa có cấu hình
            // mặc định cảnh báo ở 80%
            decimal nguongCanhBao =
                cauHinh?.NguongCanhBao ?? 80.00m;


            // Lấy các khung giờ
            var khungGios =
                _context.KhungGios
                    .Include(k => k.BacSi)
                    .Where(k =>
                        k.SoSlotToiDa > 0 &&
                        k.SoSlotDaDat > 0)
                    .ToList();


            // Lọc những khung giờ đạt ngưỡng
            var ketQua =
                khungGios
                    .Where(k =>
                    {
                        decimal tyLe =
                            (decimal)k.SoSlotDaDat /
                            k.SoSlotToiDa *
                            100;

                        return tyLe >= nguongCanhBao;
                    })
                    .OrderByDescending(k =>
                        (decimal)k.SoSlotDaDat /
                        k.SoSlotToiDa)
                    .ToList();


            return ketQua;
        }
    }
}
