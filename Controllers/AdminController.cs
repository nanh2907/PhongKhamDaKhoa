using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Services;
using PhongKhamDaKhoa.DTOs.Admin;

namespace PhongKhamDaKhoa.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminAccountService _accountService;
        private readonly AdminConfigurationService _configurationService;
        private readonly AdminStatisticsService _statisticsService;

        public AdminController(
            AdminAccountService accountService, 
            AdminConfigurationService configurationService,
             AdminStatisticsService statisticsService)
        {
            _accountService = accountService;
            _configurationService = configurationService;
            _statisticsService = statisticsService;
        }

        [HttpGet]
        public IActionResult Accounts(
    string? search,
    string? loaiTaiKhoan,
    string? trangThai)
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập trang này.";

                return RedirectToAction("Login", "Auth");
            }

            var accounts = _accountService.GetAllAccounts();

            // ============================
            // TÌM KIẾM
            // ============================

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                accounts = accounts
                    .Where(x =>
                        x.TenDangNhap.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.HoTen.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }


            // ============================
            // LỌC LOẠI TÀI KHOẢN
            // ============================

            if (!string.IsNullOrWhiteSpace(loaiTaiKhoan)
                && loaiTaiKhoan != "TatCa")
            {
                accounts = accounts
                    .Where(x =>
                        x.LoaiTaiKhoan == loaiTaiKhoan)
                    .ToList();
            }


            // ============================
            // LỌC TRẠNG THÁI
            // ============================

            if (!string.IsNullOrWhiteSpace(trangThai)
                && trangThai != "TatCa")
            {
                accounts = accounts
                    .Where(x =>
                        x.TrangThai == trangThai)
                    .ToList();
            }


            ViewBag.Search = search;
            ViewBag.LoaiTaiKhoan = loaiTaiKhoan;
            ViewBag.TrangThai = trangThai;

            return View(accounts);
        }

        [HttpGet]
        public IActionResult CreateAccount()
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập trang này.";

                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAccount(CreateAdminAccountDto dto)
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập chức năng này.";

                return RedirectToAction("Login", "Auth");
            }

            bool success = _accountService.CreateAccount(dto, out string error);

            if (!success)
            {
                ViewBag.Error = error;

                return View(dto);
            }

            TempData["Success"] =
                "Tạo tài khoản thành công.";

            return RedirectToAction("Accounts");
        }

        [HttpGet]
        public IActionResult EditAccount(int id)
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập trang này.";

                return RedirectToAction("Login", "Auth");
            }

            var account =
                _accountService.GetAccountById(id);

            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAccount(
     int MaTaiKhoan,
     string HoTen,
     string? SoDienThoai,
     string? MatKhauMoi,
     string? XacNhanMatKhau)
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập chức năng này.";

                return RedirectToAction("Login", "Auth");
            }

            // Nếu có nhập mật khẩu thì phải xác nhận
            if (!string.IsNullOrWhiteSpace(MatKhauMoi))
            {
                if (MatKhauMoi != XacNhanMatKhau)
                {
                    TempData["Loi"] =
                        "Mật khẩu xác nhận không khớp.";

                    return RedirectToAction(
                        nameof(EditAccount),
                        new { id = MaTaiKhoan });
                }
            }

            _accountService.UpdateAccount(
                MaTaiKhoan,
                HoTen,
                SoDienThoai,
                MatKhauMoi);

            TempData["ThanhCong"] =
                "Cập nhật tài khoản thành công.";

            return RedirectToAction(nameof(Accounts));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAccount(int id)
        {
            bool success = _accountService.DeleteAccount(id, out string error);

            if (!success)
            {
                TempData["Error"] = error;
                return RedirectToAction("Accounts");
            }

            TempData["Success"] = "Xóa tài khoản thành công.";

            return RedirectToAction("Accounts");
        }


        [HttpGet]
        public IActionResult Reports()
        {
            var vaiTro =
                HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập trang này.";

                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        [HttpGet]
        public IActionResult Configuration()
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền truy cập trang này.";

                return RedirectToAction("Login", "Auth");
            }

            var config =
                _configurationService.GetConfiguration();

            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Configuration(
    decimal NguongCanhBao,
    int ThoiHanHuyToiThieu)
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (vaiTro != "QuanTriVien")
            {
                TempData["Loi"] =
                    "Bạn không có quyền thực hiện chức năng này.";

                return RedirectToAction("Login", "Auth");
            }


            bool success =
                _configurationService.UpdateConfiguration(
                    NguongCanhBao,
                    ThoiHanHuyToiThieu,
                    out string error);


            if (!success)
            {
                TempData["Error"] = error;

                return RedirectToAction(nameof(Configuration));
            }


            TempData["Success"] =
                "Cập nhật cấu hình thành công.";

            return RedirectToAction(nameof(Configuration));
        }
    }
}