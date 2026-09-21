using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Services;

namespace PhongKhamDaKhoa.Controllers
{
    public class DoctorController : Controller
    {
        private readonly DoctorService _doctorService;


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public DoctorController(
            DoctorService doctorService)
        {
            _doctorService =
                doctorService;
        }


        // =====================================================
        // TRANG LỊCH KHÁM CỦA BÁC SĨ
        // =====================================================

        [HttpGet]
        public IActionResult Index(
            DateOnly? ngay)
        {
            // =============================================
            // 1. KIỂM TRA ĐĂNG NHẬP
            // =============================================

            var vaiTro =
                HttpContext.Session.GetString(
                    "VaiTro"
                );


            if (vaiTro != "BacSi")
            {
                return RedirectToAction(
                    "Login",
                    "Auth"
                );
            }


            // =============================================
            // 2. LẤY MÃ TÀI KHOẢN
            // =============================================

            var maTaiKhoan =
                HttpContext.Session.GetInt32(
                    "MaTaiKhoan"
                );


            if (maTaiKhoan == null)
            {
                return RedirectToAction(
                    "Login",
                    "Auth"
                );
            }


            // =============================================
            // 3. LẤY THÔNG TIN BÁC SĨ
            // =============================================

            var bacSi =
                _doctorService.GetBacSiByTaiKhoan(
                    maTaiKhoan.Value
                );


            if (bacSi == null)
            {
                return NotFound(
                    "Không tìm thấy thông tin bác sĩ."
                );
            }


            // =============================================
            // 4. XÁC ĐỊNH NGÀY ĐANG XEM
            // =============================================

            var selectedDate =
                ngay ??
                DateOnly.FromDateTime(
                    DateTime.Today
                );


            // =============================================
            // 5. LẤY LỊCH KHÁM
            //
            // GetLichKham trả về List<LichHen>
            //
            // KHỚP VỚI VIEW:
            //
            // @model List<LichHen>
            // =============================================

            var lichKham =
                _doctorService.GetLichKham(
                    bacSi.MaBacSi,
                    selectedDate
                );


            // =============================================
            // 6. LẤY DANH SÁCH NGÀY CÓ LỊCH
            // =============================================

            var ngayKham =
                _doctorService.GetNgayKham(
                    bacSi.MaBacSi
                );


            // =============================================
            // 7. GỬI DỮ LIỆU SANG VIEW
            // =============================================

            ViewBag.BacSi =
                bacSi;

            ViewBag.NgayKham =
                ngayKham;

            ViewBag.SelectedDate =
                selectedDate;


            return View(
                lichKham
            );
        }


        // =====================================================
        // CẬP NHẬT TRẠNG THÁI LỊCH HẸN
        // =====================================================

        [HttpPost]

        [ValidateAntiForgeryToken]

        public IActionResult CapNhatTrangThai(
            int maLichHen,
            string trangThai,
            DateOnly? ngay)
        {
            // =============================================
            // 1. KIỂM TRA QUYỀN
            // =============================================

            var vaiTro =
                HttpContext.Session.GetString(
                    "VaiTro"
                );


            if (vaiTro != "BacSi")
            {
                return RedirectToAction(
                    "Login",
                    "Auth"
                );
            }


            // =============================================
            // 2. LẤY TÀI KHOẢN ĐĂNG NHẬP
            // =============================================

            var maTaiKhoan =
                HttpContext.Session.GetInt32(
                    "MaTaiKhoan"
                );


            if (maTaiKhoan == null)
            {
                return RedirectToAction(
                    "Login",
                    "Auth"
                );
            }


            // =============================================
            // 3. LẤY THÔNG TIN BÁC SĨ
            // =============================================

            var bacSi =
                _doctorService.GetBacSiByTaiKhoan(
                    maTaiKhoan.Value
                );


            if (bacSi == null)
            {
                return NotFound(
                    "Không tìm thấy thông tin bác sĩ."
                );
            }


            // =============================================
            // 4. CẬP NHẬT QUA SERVICE
            // =============================================

            var result =
                _doctorService.CapNhatTrangThai(
                    maLichHen,
                    bacSi.MaBacSi,
                    trangThai
                );


            // =============================================
            // 5. THÔNG BÁO
            // =============================================

            if (result.Success)
            {
                TempData["ThongBao"] =
                    result.Message;
            }
            else
            {
                TempData["Loi"] =
                    result.Message;
            }


            // =============================================
            // 6. QUAY LẠI ĐÚNG NGÀY ĐANG XEM
            // =============================================

            return RedirectToAction(
                nameof(Index),
                new
                {
                    ngay =
                        ngay
                }
            );
        }
    }
}