using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Models;
using PhongKhamDaKhoa.Services;

namespace PhongKhamDaKhoa.API
{
    [Route("api/appointment")]
    [ApiController]
    public class AppointmentApiController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentApiController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet("chuyen-khoa")]
        public IActionResult GetChuyenKhoa()
        {
            var data = _appointmentService.GetChuyenKhoas()
                .Select(c => new { c.MaChuyenKhoa, c.TenChuyenKhoa });
            return Ok(data);
        }

        [HttpGet("bac-si")]
        public IActionResult GetBacSi([FromQuery] int maChuyenKhoa)
        {
            if (maChuyenKhoa <= 0) return BadRequest(new { message = "Thiếu mã chuyên khoa." });

            var data = _appointmentService.GetBacSiTheoChuyenKhoa(maChuyenKhoa)
                .Select(b => new { b.MaBacSi, b.HoTen });
            return Ok(data);
        }

        [HttpGet("ngay-kham")]
        public IActionResult GetNgayKham([FromQuery] int maBacSi)
        {
            if (maBacSi <= 0) return BadRequest(new { message = "Thiếu mã bác sĩ." });

            var data = _appointmentService.GetNgayConLichCuaBacSi(maBacSi)
                .Select(d => d.ToString("yyyy-MM-dd"));
            return Ok(data);
        }

        [HttpGet("khung-gio")]
        public IActionResult GetKhungGio([FromQuery] int maBacSi, [FromQuery] DateOnly ngay)
        {
            if (maBacSi <= 0) return BadRequest(new { message = "Thiếu mã bác sĩ." });

            var data = _appointmentService.GetKhungGioTheoNgay(maBacSi, ngay)
                .Select(k => new
                {
                    k.MaKhungGio,
                    GioBatDau = k.GioBatDau.ToString("HH:mm"),
                    GioKetThuc = k.GioKetThuc.ToString("HH:mm")
                });
            return Ok(data);
        }

        // Kiểm tra khung giờ khi bệnh nhân bấm chọn -> quyết định Xác nhận hay Gợi ý
        [HttpGet("kiem-tra/{maKhungGio}")]
        public IActionResult KiemTraKhungGio(int maKhungGio)
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                return Unauthorized(new
                {
                    message = "Vui lòng đăng nhập để kiểm tra khung giờ."
                });
            }

            var result = _appointmentService.CheckAppointment(
                maTaiKhoan.Value,
                maKhungGio);

            return Ok(result);
        }

        public class XacNhanRequest
        {
            public int MaKhungGio { get; set; }
        }

        [HttpPost("xac-nhan")]
        public IActionResult XacNhan([FromBody] XacNhanRequest request)
        {
            // Project dùng Session để lưu đăng nhập, không dùng Claims/[Authorize]
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (maTaiKhoan == null)
            {
                return Unauthorized(new { message = "Vui lòng đăng nhập để đặt lịch." });
            }

            if (request.MaKhungGio <= 0)
            {
                return BadRequest(new { message = "Thiếu mã khung giờ." });
            }

            var (success, message, data) = _appointmentService.ConfirmAppointment(
                maTaiKhoan.Value, request.MaKhungGio);

            if (!success)
            {
                return Conflict(new { message });
            }

            return Ok(new { message, data });
        }


        public class HuyLichRequest
        {
            public int MaLichHen { get; set; }
        }

        [HttpPost("huy-lich")]
        public IActionResult HuyLich([FromBody] HuyLichRequest request)
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (maTaiKhoan == null)
            {
                return Unauthorized(new { message = "Vui lòng đăng nhập." });
            }

            if (request.MaLichHen <= 0)
            {
                return BadRequest(new { message = "Thiếu mã lịch hẹn." });
            }

            var (success, message) = _appointmentService.HuyLichHen(maTaiKhoan.Value, request.MaLichHen);

            if (!success)
            {
                return Conflict(new { message });
            }

            return Ok(new { message });
        }

        [HttpGet("lich-cua-toi")]
        public IActionResult LichCuaToi()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (maTaiKhoan == null)
            {
                return Unauthorized(new { message = "Vui lòng đăng nhập." });
            }

            var data = _appointmentService.GetLichHenCuaBenhNhan(maTaiKhoan.Value);
            return Ok(data);
        }

        [HttpGet("thong-bao")]
        public IActionResult ThongBaoCuaToi()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (maTaiKhoan == null)
            {
                return Unauthorized(new { message = "Vui lòng đăng nhập." });
            }

            var data = _appointmentService.GetThongBaoCuaBenhNhan(maTaiKhoan.Value);
            return Ok(data);
        }
    }
}