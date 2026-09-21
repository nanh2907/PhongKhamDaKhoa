using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.DTOs.Appointment;
using PhongKhamDaKhoa.Services;

namespace PhongKhamDaKhoa.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AppointmentService _appointmentService;

        public AppointmentController(
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        // =====================================================
        // GET: /Appointment/Create
        // Hiển thị giao diện đặt lịch
        // =====================================================
        [HttpGet]
        public IActionResult Create()
        {
            var maTaiKhoan =
                HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                TempData["Loi"] =
                    "Vui lòng đăng nhập để đặt lịch khám.";

                return RedirectToAction("Login", "Auth");
            }

            // Lấy toàn bộ khung giờ từ hôm nay trở đi
            var khungGios = _context.KhungGios
                .Include(k => k.BacSi)
                    .ThenInclude(b => b.ChuyenKhoa)
                .Where(k =>
                    k.NgayKham >=
                    DateOnly.FromDateTime(DateTime.Today))
                .OrderBy(k => k.NgayKham)
                .ThenBy(k => k.GioBatDau)
                .ToList();

            return View(khungGios);
        }


        // =====================================================
        // POST: /Appointment/Create
        // Bệnh nhân chọn khung giờ
        // Chỉ kiểm tra, CHƯA đặt lịch
        // =====================================================
        [HttpPost]
        public IActionResult Create(CreateAppointmentDto request)
        {
            var maTaiKhoan =
                HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                TempData["Loi"] =
                    "Vui lòng đăng nhập để đặt lịch khám.";

                return RedirectToAction("Login", "Auth");
            }

            var result =
                _appointmentService.CheckAppointment(
                        maTaiKhoan.Value,
                        request.MaKhungGio);

            // Khung giờ không tồn tại
            if (!result.Success && !result.NeedSuggestion)
            {
                TempData["Loi"] = result.Message;

                return RedirectToAction("Create");
            }

            // Sắp đầy hoặc đã đầy
            if (result.NeedSuggestion)
            {
                return View("Suggestion", result);
            }

            // Còn chỗ
            return View("Confirm", result);
        }


        // =====================================================
        // POST: /Appointment/Confirm
        // Xác nhận đặt lịch
        // =====================================================
        [HttpPost]
        public IActionResult Confirm(int maKhungGio)
        {
            var maTaiKhoan =
                HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                TempData["Loi"] =
                    "Vui lòng đăng nhập để đặt lịch khám.";

                return RedirectToAction("Login", "Auth");
            }

            var result =
                _appointmentService.ConfirmAppointment(
                    maTaiKhoan.Value,
                    maKhungGio);

            if (!result.Success)
            {
                TempData["Loi"] = result.Message;

                return RedirectToAction("Create");
            }

            TempData["ThongBao"] =
                result.Message;

            return RedirectToAction("MyAppointment");
        }


        // =====================================================
        // GET: /Appointment/MyAppointment
        // Hiển thị lịch hẹn của bệnh nhân
        // =====================================================
        [HttpGet]
        public IActionResult MyAppointment()
        {
            var maTaiKhoan =
                HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                TempData["Loi"] =
                    "Vui lòng đăng nhập để xem lịch hẹn.";

                return RedirectToAction("Login", "Auth");
            }

            // Tìm bệnh nhân tương ứng với tài khoản đăng nhập
            var benhNhan = _context.BenhNhans
                .FirstOrDefault(b =>
                    b.MaTaiKhoan == maTaiKhoan.Value);

            if (benhNhan == null)
            {
                TempData["Loi"] =
                    "Không tìm thấy hồ sơ bệnh nhân.";

                return NotFound();
            }

            // Lấy danh sách lịch hẹn
            var appointments = _context.LichHens
                .Include(l => l.KhungGio)
                    .ThenInclude(k => k.BacSi)
                        .ThenInclude(b => b.ChuyenKhoa)
                .Where(l =>
                    l.MaBenhNhan ==
                    benhNhan.MaBenhNhan)
                .OrderByDescending(l =>
                    l.ThoiGianDat)
                .ToList();

            return View(appointments);
        }

        // =====================================================
        // POST: /Appointment/Cancel
        // Bệnh nhân hủy lịch hẹn
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int maLichHen)
        {
            var maTaiKhoan =
                HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                TempData["Loi"] =
                    "Vui lòng đăng nhập.";

                return RedirectToAction(
                    "Login",
                    "Auth");
            }


            if (maLichHen <= 0)
            {
                TempData["Loi"] =
                    "Mã lịch hẹn không hợp lệ.";

                return RedirectToAction(
                    "MyAppointment");
            }


            // =================================================
            // Gọi Service
            //
            // Service sẽ kiểm tra:
            // - Lịch có thuộc bệnh nhân không
            // - Trạng thái lịch
            // - Còn đủ 24 giờ hay không
            // - Đổi trạng thái thành DaHuy
            // - Trả lại slot
            // - Tạo thông báo
            // =================================================

            var result =
                _appointmentService.HuyLichHen(
                    maTaiKhoan.Value,
                    maLichHen);


            if (!result.Success)
            {
                TempData["Loi"] =
                    result.Message;

                return RedirectToAction(
                    "MyAppointment");
            }


            TempData["ThongBao"] =
                result.Message;


            return RedirectToAction(
                "MyAppointment");
        }

        [HttpGet]
        public IActionResult Notifications()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var data = _appointmentService.GetThongBaoCuaBenhNhan(
                maTaiKhoan.Value);

            return View(data);
        }
    }
}