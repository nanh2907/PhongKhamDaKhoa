using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Services
{
    public class DoctorService
    {
        private readonly ApplicationDbContext _context;

        public DoctorService(ApplicationDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // LẤY THÔNG TIN BÁC SĨ THEO TÀI KHOẢN
        // =====================================================

        public BacSi? GetBacSiByTaiKhoan(
            int maTaiKhoan)
        {
            return _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .FirstOrDefault(
                    b => b.MaTaiKhoan == maTaiKhoan
                );
        }


        // =====================================================
        // LẤY LỊCH HẸN KHÁM CỦA BÁC SĨ THEO NGÀY
        //
        // Chỉ lấy các lịch bác sĩ cần xử lý:
        //
        // ChoKham
        //     ↓
        // DangKham
        //     ↓
        // HoanThanh
        // =====================================================

        public List<LichHen> GetLichKham(
            int maBacSi,
            DateOnly ngayKham)
        {
            return _context.LichHens

                // Thông tin bệnh nhân
                .Include(l => l.BenhNhan)

                // Thông tin khung giờ
                .Include(l => l.KhungGio)

                .Where(l =>

                    l.KhungGio != null &&

                    l.KhungGio.MaBacSi ==
                        maBacSi &&

                    l.KhungGio.NgayKham ==
                        ngayKham &&

                    (
                        l.TrangThai == "ChoKham" ||
                        l.TrangThai == "DangKham" ||
                        l.TrangThai == "HoanThanh"
                    )
                )

                // Sắp xếp theo giờ khám
                .OrderBy(l =>
                    l.KhungGio!.GioBatDau
                )

                // Nếu cùng giờ thì theo thời gian đặt
                .ThenBy(l =>
                    l.ThoiGianDat
                )

                .ToList();
        }


        // =====================================================
        // LẤY DANH SÁCH CÁC NGÀY CÓ LỊCH KHÁM
        // =====================================================

        public List<DateOnly> GetNgayKham(
            int maBacSi)
        {
            return _context.KhungGios

                .Where(k =>
                    k.MaBacSi == maBacSi
                )

                .Select(k =>
                    k.NgayKham
                )

                .Distinct()

                .OrderBy(d =>
                    d
                )

                .ToList();
        }


        // =====================================================
        // CẬP NHẬT TRẠNG THÁI LỊCH HẸN
        //
        // Chỉ cho phép:
        //
        // ChoKham
        //     ↓
        // DangKham
        //     ↓
        // HoanThanh
        // =====================================================

        public (bool Success, string Message)
            CapNhatTrangThai(
                int maLichHen,
                int maBacSi,
                string trangThaiMoi)
        {
            // =================================================
            // TÌM LỊCH HẸN
            // =================================================

            var lichHen =
                _context.LichHens

                    .Include(l =>
                        l.KhungGio
                    )

                    .FirstOrDefault(l =>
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


            // =================================================
            // KIỂM TRA LỊCH HẸN CÓ THUỘC
            // BÁC SĨ ĐANG ĐĂNG NHẬP KHÔNG
            // =================================================

            if (
                lichHen.KhungGio == null ||
                lichHen.KhungGio.MaBacSi
                    != maBacSi
            )
            {
                return (
                    false,
                    "Bạn không có quyền thao tác trên lịch hẹn này."
                );
            }


            // =================================================
            // KIỂM TRA LUỒNG CHUYỂN TRẠNG THÁI
            // =================================================

            if (
                lichHen.TrangThai == "ChoKham" &&
                trangThaiMoi == "DangKham"
            )
            {
                lichHen.TrangThai =
                    "DangKham";
            }

            else if (
                lichHen.TrangThai == "DangKham" &&
                trangThaiMoi == "HoanThanh"
            )
            {
                lichHen.TrangThai =
                    "HoanThanh";
            }

            else
            {
                return (
                    false,
                    "Không thể chuyển trạng thái theo luồng hiện tại."
                );
            }


            // =================================================
            // LƯU DATABASE
            // =================================================

            _context.SaveChanges();


            // =================================================
            // THÔNG BÁO
            // =================================================

            string message;

            if (trangThaiMoi == "DangKham")
            {
                message =
                    "Đã chuyển bệnh nhân sang trạng thái Đang khám.";
            }
            else
            {
                message =
                    "Đã hoàn thành khám bệnh nhân.";
            }


            return (
                true,
                message
            );
        }
    }
}