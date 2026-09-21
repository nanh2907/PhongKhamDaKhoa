using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Services;
using PhongKhamDaKhoa.DTOs.Admin;

namespace PhongKhamDaKhoa.API
{
    [Route("api/admin")]
    [ApiController]
    public class AdminApiController : ControllerBase
    {
        private readonly AdminStatisticsService _statisticsService;
        private readonly AdminAccountService _accountService;
        private readonly AdminConfigurationService _configurationService;

        public AdminApiController(
            AdminStatisticsService statisticsService,
            AdminAccountService accountService,
            AdminConfigurationService configurationService)
        {
            _statisticsService = statisticsService;
            _accountService = accountService;
            _configurationService = configurationService;
        }

        private bool IsAdmin(out IActionResult? error)
        {
            error = null;

            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (maTaiKhoan == null)
            {
                error = Unauthorized(new { message = "Vui lòng đăng nhập." });
                return false;
            }

            var vaiTro = HttpContext.Session.GetString("VaiTro");
            if (vaiTro != "QuanTriVien")
            {
                error = StatusCode(403, new { message = "Bạn không có quyền truy cập chức năng này." });
                return false;
            }

            return true;
        }

        // =====================================================
        // THỐNG KÊ (giữ nguyên như cũ, chỉ đổi route đầy đủ)
        // =====================================================

        // GET /api/admin/thong-ke/tong-quan
        [HttpGet("thong-ke/tong-quan")]
        public IActionResult TongQuan([FromQuery] DateOnly tuNgay, [FromQuery] DateOnly denNgay)
        {
            if (!IsAdmin(out var error)) return error!;

            return Ok(_statisticsService.GetTongQuan(tuNgay, denNgay));
        }

        [HttpGet("thong-ke/theo-khung-gio")]
        public IActionResult GetThongKeTheoKhungGio(
     DateOnly tuNgay,
     DateOnly denNgay)
        {
            var data = _statisticsService.GetThongKeTheoKhungGio(tuNgay, denNgay);

            return Ok(data);
        }

        // GET /api/admin/thong-ke/qua-tai
        [HttpGet("thong-ke/qua-tai")]
        public IActionResult QuaTai([FromQuery] DateOnly? ngay)
        {
            if (!IsAdmin(out var error)) return error!;

            var ngayXem = ngay ?? DateOnly.FromDateTime(DateTime.Today);
            return Ok(_statisticsService.GetKhungGioQuaTai(ngayXem));
        }

        // =====================================================
        // ACCOUNTS
        // =====================================================

        // GET /api/admin/accounts?search=&loaiTaiKhoan=&trangThai=
        [HttpGet("accounts")]
        public IActionResult GetAccounts(
            [FromQuery] string? search,
            [FromQuery] string? loaiTaiKhoan,
            [FromQuery] string? trangThai)
        {
            if (!IsAdmin(out var error)) return error!;

            var accounts = _accountService.GetAllAccounts();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                accounts = accounts
                    .Where(x =>
                        x.TenDangNhap.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        x.HoTen.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(loaiTaiKhoan) && loaiTaiKhoan != "TatCa")
            {
                accounts = accounts.Where(x => x.LoaiTaiKhoan == loaiTaiKhoan).ToList();
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "TatCa")
            {
                accounts = accounts.Where(x => x.TrangThai == trangThai).ToList();
            }

            return Ok(accounts);
        }

        // GET /api/admin/accounts/{id}
        [HttpGet("accounts/{id}")]
        public IActionResult GetAccountById(int id)
        {
            if (!IsAdmin(out var error)) return error!;

            var account = _accountService.GetAccountById(id);
            if (account == null)
                return NotFound(new { message = "Không tìm thấy tài khoản." });

            return Ok(account);
        }

        // POST /api/admin/accounts
        [HttpPost("accounts")]
        public IActionResult CreateAccount([FromBody] CreateAdminAccountDto dto)
        {
            if (!IsAdmin(out var error)) return error!;

            bool success = _accountService.CreateAccount(dto, out string message);

            if (!success)
                return Conflict(new { message });

            return Ok(new { message = "Tạo tài khoản thành công." });
        }

        // PUT /api/admin/accounts/{id}
        public class UpdateAccountRequest
        {
            public string HoTen { get; set; } = "";
            public string? SoDienThoai { get; set; }
            public string? MatKhauMoi { get; set; }
            public string? XacNhanMatKhau { get; set; }
        }

        [HttpPut("accounts/{id}")]
        public IActionResult UpdateAccount(int id, [FromBody] UpdateAccountRequest request)
        {
            if (!IsAdmin(out var error)) return error!;

            if (!string.IsNullOrWhiteSpace(request.MatKhauMoi)
                && request.MatKhauMoi != request.XacNhanMatKhau)
            {
                return BadRequest(new { message = "Mật khẩu xác nhận không khớp." });
            }

            try
            {
                _accountService.UpdateAccount(id, request.HoTen, request.SoDienThoai, request.MatKhauMoi);
                return Ok(new { message = "Cập nhật tài khoản thành công." });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE /api/admin/accounts/{id}
        [HttpDelete("accounts/{id}")]
        public IActionResult DeleteAccount(int id)
        {
            if (!IsAdmin(out var error)) return error!;

            bool success = _accountService.DeleteAccount(id, out string message);

            if (!success)
                return Conflict(new { message });

            return Ok(new { message = "Xóa tài khoản thành công." });
        }

        // =====================================================
        // CONFIG
        // =====================================================

        // GET /api/admin/config
        [HttpGet("config")]
        public IActionResult GetConfiguration()
        {
            if (!IsAdmin(out var error)) return error!;

            var config = _configurationService.GetConfiguration();
            return Ok(config);
        }

        public class UpdateConfigRequest
        {
            public decimal NguongCanhBao { get; set; }
            public int ThoiHanHuyToiThieu { get; set; }
        }

        // PUT /api/admin/config
        [HttpPut("config")]
        public IActionResult UpdateConfiguration([FromBody] UpdateConfigRequest request)
        {
            if (!IsAdmin(out var error)) return error!;

            bool success = _configurationService.UpdateConfiguration(
                request.NguongCanhBao,
                request.ThoiHanHuyToiThieu,
                out string message);

            if (!success)
                return Conflict(new { message });

            return Ok(new { message = "Cập nhật cấu hình thành công." });
        }
    }
}