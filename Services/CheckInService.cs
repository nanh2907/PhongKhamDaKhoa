using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.DTOs.Reception;

namespace PhongKhamDaKhoa.Services
{
    public class CheckInService
    {
        private readonly ApplicationDbContext _context;

        public CheckInService(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // LẤY DANH SÁCH LỊCH HẸN THEO NGÀY
        //
        // KHÔNG PHÂN TRANG
        //
        // Có thể tìm theo mã lịch hẹn
        // =========================================================
        public List<LichHenCheckInDto> GetDanhSachCheckIn(
            DateOnly ngay,
            string? maLichHenSearch)
        {
            var query = _context.LichHens

                // Lấy thông tin khung giờ
                .Include(l => l.KhungGio)

                    // Lấy bác sĩ từ khung giờ
                    .ThenInclude(k => k!.BacSi)

                        // Lấy chuyên khoa của bác sĩ
                        .ThenInclude(b => b!.ChuyenKhoa)

                // Lấy bệnh nhân
                .Include(l => l.BenhNhan)

                // Lọc theo ngày khám
                .Where(l =>
                    l.KhungGio != null &&
                    l.KhungGio.NgayKham == ngay
                );


            // =====================================================
            // TÌM THEO MÃ LỊCH HẸN
            // =====================================================

            if (!string.IsNullOrWhiteSpace(
                    maLichHenSearch)
                &&
                int.TryParse(
                    maLichHenSearch,
                    out int maLichHen))
            {
                query = query.Where(
                    l => l.MaLichHen == maLichHen
                );
            }


            // =====================================================
            // LẤY DỮ LIỆU
            // =====================================================

            return query

                .OrderBy(
                    l => l.KhungGio!.GioBatDau
                )

                .Select(l => new LichHenCheckInDto
                {
                    // =================================================
                    // LỊCH HẸN
                    // =================================================

                    MaLichHen =
                        l.MaLichHen,


                    // =================================================
                    // GIỜ KHÁM
                    // =================================================

                    GioBatDau =
                        l.KhungGio!.GioBatDau,

                    GioKetThuc =
                        l.KhungGio!.GioKetThuc,


                    // =================================================
                    // BỆNH NHÂN
                    // =================================================

                    TenBenhNhan =
                        l.BenhNhan != null
                            ? l.BenhNhan.HoTen
                            : "",

                    SoDienThoai =
                        l.BenhNhan != null
                            ? l.BenhNhan.SoDienThoai
                            : "",


                    // =================================================
                    // BÁC SĨ
                    // =================================================

                    TenBacSi =
                        l.KhungGio != null &&
                        l.KhungGio.BacSi != null
                            ? l.KhungGio.BacSi.HoTen
                            : "",


                    // =================================================
                    // CHUYÊN KHOA
                    // =================================================

                    TenChuyenKhoa =
                        l.KhungGio != null &&
                        l.KhungGio.BacSi != null &&
                        l.KhungGio.BacSi.ChuyenKhoa != null
                            ? l.KhungGio
                                .BacSi
                                .ChuyenKhoa
                                .TenChuyenKhoa
                            : "",


                    // =================================================
                    // TRẠNG THÁI
                    // =================================================

                    TrangThai =
                        l.TrangThai
                })

                .ToList();
        }


        // =========================================================
        // CẬP NHẬT TRẠNG THÁI CHECK-IN
        //
        // Chỉ cho phép:
        //
        // DaDatLich
        //      ↓
        // ChoKham
        //
        // hoặc
        //
        // DaDatLich
        //      ↓
        // KhongDenKham
        //
        // Bác sĩ sẽ tiếp tục:
        //
        // ChoKham
        //      ↓
        // DangKham
        //      ↓
        // HoanThanh
        // =========================================================
        public (bool Success, string Message)
            CapNhatTrangThai(
                int maLichHen,
                string trangThaiMoi)
        {
            // =====================================================
            // TRẠNG THÁI ĐƯỢC PHÉP CHO NHÂN VIÊN TIẾP NHẬN
            // =====================================================

            var trangThaiHopLe = new[]
            {
                "ChoKham",
                "KhongDenKham"
            };


            if (!trangThaiHopLe.Contains(
                    trangThaiMoi))
            {
                return (
                    false,
                    "Trạng thái không hợp lệ."
                );
            }

            // =====================================================
            // TÌM LỊCH HẸN
            // =====================================================

            var lichHen =
                _context.LichHens
                    .FirstOrDefault(
                        l =>
                            l.MaLichHen ==
                            maLichHen
                    );


            if (lichHen == null)
            {
                return (
                    false,
                    "Không tìm thấy lịch hẹn."
                );
            }


            // =====================================================
            // CHỈ ĐƯỢC CHECK-IN LỊCH ĐÃ ĐẶT
            // =====================================================

            if (lichHen.TrangThai !=
                "DaDatLich")
            {
                return (
                    false,
                    "Lịch hẹn này đã được xử lý, không thể cập nhật lại."
                );
            }


            // =====================================================
            // CẬP NHẬT TRẠNG THÁI
            // =====================================================

            lichHen.TrangThai =
                trangThaiMoi;


            _context.SaveChanges();


            return (
                true,
                "Cập nhật trạng thái thành công."
            );
        }
    }
}