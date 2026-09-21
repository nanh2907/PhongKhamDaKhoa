using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Services;

namespace PhongKhamDaKhoa.Controllers
{
    public class ReceptionController : Controller
    {
        private readonly CheckInService _checkInService;
        private readonly KhungGioService _khungGioService;

        public ReceptionController(
            CheckInService checkInService,
            KhungGioService khungGioService)
        {
            _checkInService = checkInService;
            _khungGioService = khungGioService;
        }


        // =====================================================
        // CHECK-IN
        // GET: /Reception/CheckIn
        // =====================================================

        [HttpGet]
        public IActionResult CheckIn(
            DateOnly? ngay,
            string? maLichHen)
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập trang này.";

                return RedirectToAction(
                    "Login",
                    "Auth");
            }

            ViewBag.TenNhanVien =
                HttpContext.Session.GetString("HoTen")
                ?? "Nhân viên";


            // Nếu không chọn ngày
            // thì lấy ngày hôm nay
            DateOnly ngayCheckIn =
                ngay ?? DateOnly.FromDateTime(
                    DateTime.Today);


            var danhSach =
                _checkInService.GetDanhSachCheckIn(
                    ngayCheckIn,
                    maLichHen);


            ViewBag.Ngay =
                ngayCheckIn;

            ViewBag.MaLichHen =
                maLichHen;


            return View(danhSach);
        }


        // =====================================================
        // CẬP NHẬT TRẠNG THÁI CHECK-IN
        // POST: /Reception/UpdateStatus
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(
            int maLichHen,
            string trangThaiMoi)
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền thực hiện thao tác này.";

                return RedirectToAction(
                    "Login",
                    "Auth");
            }


            var result =
                _checkInService.CapNhatTrangThai(
                    maLichHen,
                    trangThaiMoi);


            if (!result.Success)
            {
                TempData["Loi"] =
                    result.Message;
            }
            else
            {
                TempData["ThongBao"] =
                    result.Message;
            }


            return RedirectToAction(
                "CheckIn");
        }


        // =====================================================
        // KHAI BÁO KHUNG GIỜ
        // GET: /Reception/TimeSlots
        // =====================================================

        [HttpGet]
        public IActionResult TimeSlots(int? maBacSi,
    DateOnly? ngayKham)

        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập chức năng này.";

                return RedirectToAction(
                    "Login",
                    "Auth");
            }


            // Tên nhân viên hiển thị trên layout
            ViewBag.TenNhanVien =
                HttpContext.Session.GetString("HoTen")
                ?? "Nhân viên";


            // =================================================
            // DANH SÁCH BÁC SĨ
            // =================================================

            ViewBag.BacSis =
                _khungGioService.GetDanhSachBacSi();


            // =================================================
            // DANH SÁCH KHUNG GIỜ CẢNH BÁO
            // =================================================

            ViewBag.KhungGioCanhBao =
                _khungGioService.GetKhungGioCanhBao();


            return View();
        }


        // =====================================================
        // LẤY KHUNG GIỜ THEO BÁC SĨ + NGÀY
        //
        // GET:
        // /Reception/GetTimeslots?maBacSi=1&ngayKham=2026-08-28
        // =====================================================

        [HttpGet]
        public IActionResult GetTimeslots(
            int maBacSi,
            DateOnly? ngayKham)
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                return Unauthorized();
            }


            // Kiểm tra bác sĩ
            if (maBacSi <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Bác sĩ không hợp lệ."
                });
            }


            // =================================================
            // LẤY KHUNG GIỜ
            // =================================================

            var data =
                _khungGioService.GetKhungGios(
                    maBacSi,
                    ngayKham);


            // =================================================
            // TRẢ JSON CHO JAVASCRIPT
            // =================================================

            return Json(new
            {
                success = true,

                data = data.Select(k => new
                {
                    maKhungGio =
                        k.MaKhungGio,

                    ngayKham =
                        k.NgayKham.ToString(
                            "yyyy-MM-dd"),

                    gioBatDau =
                        k.GioBatDau.ToString(
                            "HH:mm"),

                    gioKetThuc =
                        k.GioKetThuc.ToString(
                            "HH:mm"),

                    soSlotToiDa =
                        k.SoSlotToiDa,

                    soSlotDaDat =
                        k.SoSlotDaDat
                })
            });
        }


        // =====================================================
        // THÊM KHUNG GIỜ
        //
        // POST:
        // /Reception/CreateTimeslot
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTimeslot(
            int maBacSi,
            DateOnly ngayKham,
            TimeOnly gioBatDau,
            TimeOnly gioKetThuc,
            int soSlotToiDa)
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                return Unauthorized();
            }


            // =================================================
            // GỌI SERVICE
            // =================================================

            var result =
                _khungGioService.ThemKhungGio(
                    maBacSi,
                    ngayKham,
                    gioBatDau,
                    gioKetThuc,
                    soSlotToiDa);


            // =================================================
            // THÔNG BÁO
            // =================================================

            if (!result.Success)
            {
                TempData["Loi"] =
                    result.Message;
            }
            else
            {
                TempData["ThongBao"] =
                    result.Message;
            }


            // QUAN TRỌNG:
            // Action tên là TimeSlots
            // nên Redirect cũng phải là TimeSlots
            return RedirectToAction(
     "TimeSlots",
     new
     {
         maBacSi = maBacSi,
         ngayKham = ngayKham.ToString("yyyy-MM-dd")
     });
        }


        // =====================================================
        // SỬA KHUNG GIỜ
        //
        // POST:
        // /Reception/EditTimeslot
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditTimeslot(
            int maKhungGio,
            TimeOnly gioBatDau,
            TimeOnly gioKetThuc,
            int soSlotToiDa)
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                return Unauthorized();
            }


            // =================================================
            // GỌI SERVICE
            // =================================================

            var result =
                _khungGioService.SuaKhungGio(
                    maKhungGio,
                    gioBatDau,
                    gioKetThuc,
                    soSlotToiDa);


            // =================================================
            // THÔNG BÁO
            // =================================================

            if (!result.Success)
            {
                TempData["Loi"] =
                    result.Message;
            }
            else
            {
                TempData["ThongBao"] =
                    result.Message;
            }


            return RedirectToAction(
                "TimeSlots");
        }


        // =====================================================
        // XÓA KHUNG GIỜ
        //
        // POST:
        // /Reception/DeleteTimeslot
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTimeslot(
            int maKhungGio)
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "NhanVienTiepNhan" &&
                vaiTro != "QuanTriVien")
            {
                return Unauthorized();
            }


            // =================================================
            // GỌI SERVICE
            // =================================================

            var result =
                _khungGioService.XoaKhungGio(
                    maKhungGio);


            // =================================================
            // THÔNG BÁO
            // =================================================

            if (!result.Success)
            {
                TempData["Loi"] =
                    result.Message;
            }
            else
            {
                TempData["ThongBao"] =
                    result.Message;
            }


            return RedirectToAction(
                "TimeSlots");
        }
    }
}