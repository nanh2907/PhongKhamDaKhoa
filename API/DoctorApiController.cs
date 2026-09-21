using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Services;

namespace PhongKhamDaKhoa.API
{
    [Route("api/doctor")]
    [ApiController]
    public class DoctorApiController : ControllerBase
    {
        private readonly DoctorService _doctorService;


        public DoctorApiController(
            DoctorService doctorService)
        {
            _doctorService =
                doctorService;
        }


        // =====================================================
        // KIỂM TRA QUYỀN
        // =====================================================

        private bool CoQuyen()
        {
            var vaiTro =
                HttpContext.Session.GetString(
                    "VaiTro"
                );

            return vaiTro == "BacSi";
        }


        // =====================================================
        // LẤY LỊCH KHÁM
        //
        // GET:
        // /api/doctor/lich-kham?ngay=2026-08-28
        // =====================================================

        [HttpGet("lich-kham")]

        public IActionResult GetLichKham(
            [FromQuery] DateOnly ngay)
        {
            if (!CoQuyen())
            {
                return StatusCode(
                    403,
                    new
                    {
                        message =
                            "Bạn không có quyền truy cập."
                    }
                );
            }


            var maTaiKhoan =
                HttpContext.Session.GetInt32(
                    "MaTaiKhoan"
                );


            if (maTaiKhoan == null)
            {
                return Unauthorized(
                    new
                    {
                        message =
                            "Bạn chưa đăng nhập."
                    }
                );
            }


            var bacSi =
                _doctorService.GetBacSiByTaiKhoan(
                    maTaiKhoan.Value
                );


            if (bacSi == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Không tìm thấy thông tin bác sĩ."
                    }
                );
            }


            var lichKham =
                _doctorService.GetLichKham(
                    bacSi.MaBacSi,
                    ngay
                );


            return Ok(
                new
                {
                    items = lichKham
                }
            );
        }


        // =====================================================
        // REQUEST CẬP NHẬT TRẠNG THÁI
        // =====================================================

        public class CapNhatTrangThaiRequest
        {
            public int MaLichHen { get; set; }

            public string TrangThai { get; set; } = "";
        }


        // =====================================================
        // CẬP NHẬT TRẠNG THÁI
        // =====================================================

        [HttpPost("cap-nhat-trang-thai")]

        public IActionResult CapNhatTrangThai(
            [FromBody]
            CapNhatTrangThaiRequest request)
        {
            if (!CoQuyen())
            {
                return StatusCode(
                    403,
                    new
                    {
                        message =
                            "Bạn không có quyền thực hiện chức năng này."
                    }
                );
            }


            var maTaiKhoan =
                HttpContext.Session.GetInt32(
                    "MaTaiKhoan"
                );


            if (maTaiKhoan == null)
            {
                return Unauthorized(
                    new
                    {
                        message =
                            "Bạn chưa đăng nhập."
                    }
                );
            }


            var bacSi =
                _doctorService.GetBacSiByTaiKhoan(
                    maTaiKhoan.Value
                );


            if (bacSi == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Không tìm thấy thông tin bác sĩ."
                    }
                );
            }


            var result =
                _doctorService.CapNhatTrangThai(
                    request.MaLichHen,
                    bacSi.MaBacSi,
                    request.TrangThai
                );


            if (!result.Success)
            {
                return Conflict(
                    new
                    {
                        message =
                            result.Message
                    }
                );
            }


            return Ok(
                new
                {
                    message =
                        result.Message
                }
            );
        }
    }
}
