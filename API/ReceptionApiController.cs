using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Services;

namespace PhongKhamDaKhoa.API
{
    [Route("api/reception")]
    [ApiController]
    public class ReceptionApiController : ControllerBase
    {
        private readonly CheckInService _checkInService;
        private readonly KhungGioService _khungGioService;

        public ReceptionApiController(
            CheckInService checkInService,
            KhungGioService khungGioService)
        {
            _checkInService = checkInService;
            _khungGioService = khungGioService;
        }

        // ⚠️ Đổi key/giá trị Session cho khớp với lúc đăng nhập thật 
        private bool IsTiepNhan(out IActionResult? errorResult)
        {
            errorResult = null;

            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (maTaiKhoan == null)
            {
                errorResult = Unauthorized(new { message = "Vui lòng đăng nhập." });
                return false;
            }

            if (vaiTro != "NhanVienTiepNhan"
&& vaiTro != "QuanTriVien")
            {
                errorResult = StatusCode(403, new { message = "Bạn không có quyền truy cập chức năng này." });
                return false;
            }

            return true;
        }

        // =====================================================
        // 1. TRA CỨU LỊCH HẸN THEO NGÀY (+ lọc theo mã lịch hẹn)
        // GET /api/reception/appointments?ngay=2026-08-29&maLichHenSearch=10
        // =====================================================
        [HttpGet("appointments")]
        public IActionResult GetDanhSachCheckIn(
            [FromQuery] DateOnly ngay,
            [FromQuery] string? maLichHenSearch)
        {
            if (!IsTiepNhan(out var error)) return error!;

            var data = _checkInService.GetDanhSachCheckIn(ngay, maLichHenSearch);
            return Ok(new { items = data });
        }

        // =====================================================
        // 2. CHECK-IN
        // PUT /api/reception/appointments/{maLichHen}/check-in
        // =====================================================
        [HttpPut("appointments/{maLichHen}/check-in")]
        public IActionResult CheckIn(int maLichHen)
        {
            if (!IsTiepNhan(out var error)) return error!;

            if (maLichHen <= 0)
                return BadRequest(new { message = "Thiếu mã lịch hẹn." });

            var (success, message) = _checkInService.CapNhatTrangThai(maLichHen, "ChoKham");

            if (!success)
                return Conflict(new { message });

            return Ok(new { message });
        }

        // =====================================================
        // 3. NO-SHOW
        // PUT /api/reception/appointments/{maLichHen}/no-show
        // =====================================================
        [HttpPut("appointments/{maLichHen}/no-show")]
        public IActionResult NoShow(int maLichHen)
        {
            if (!IsTiepNhan(out var error)) return error!;

            if (maLichHen <= 0)
                return BadRequest(new { message = "Thiếu mã lịch hẹn." });

            var (success, message) = _checkInService.CapNhatTrangThai(maLichHen, "KhongDenKham");

            if (!success)
                return Conflict(new { message });

            return Ok(new { message });
        }

        // =====================================================
        // 4. LẤY KHUNG GIỜ THEO BÁC SĨ (+ NGÀY tùy chọn)
        // GET /api/reception/timeslots?maBacSi=1&ngayKham=2026-08-29
        // =====================================================
        [HttpGet("timeslots")]
        public IActionResult GetKhungGio(
            [FromQuery] int maBacSi,
            [FromQuery] DateOnly? ngayKham)
        {
            if (!IsTiepNhan(out var error)) return error!;

            if (maBacSi <= 0)
                return BadRequest(new { message = "Thiếu mã bác sĩ." });

            var data = _khungGioService.GetKhungGios(maBacSi, ngayKham);
            return Ok(data);
        }

        // =====================================================
        // 5. THÊM KHUNG GIỜ MỚI
        // POST /api/reception/timeslots
        // =====================================================
        public class ThemKhungGioRequest
        {
            public int MaBacSi { get; set; }
            public DateOnly NgayKham { get; set; }
            public TimeOnly GioBatDau { get; set; }
            public TimeOnly GioKetThuc { get; set; }
            public int SoSlotToiDa { get; set; }
        }

        [HttpPost("timeslots")]
        public IActionResult ThemKhungGio([FromBody] ThemKhungGioRequest request)
        {
            if (!IsTiepNhan(out var error)) return error!;

            var (success, message) = _khungGioService.ThemKhungGio(
                request.MaBacSi,
                request.NgayKham,
                request.GioBatDau,
                request.GioKetThuc,
                request.SoSlotToiDa);

            if (!success)
                return Conflict(new { message });

            return Ok(new { message });
        }

        // =====================================================
        // 6. CẢNH BÁO QUÁ TẢI
        // GET /api/reception/notifications/warnings
        // =====================================================
        [HttpGet("notifications/warnings")]
        public IActionResult GetCanhBaoQuaTai()
        {
            if (!IsTiepNhan(out var error)) return error!;

            var data = _khungGioService.GetKhungGioCanhBao();
            return Ok(data);
        }
    }
}