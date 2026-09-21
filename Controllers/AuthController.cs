using Microsoft.AspNetCore.Mvc;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // REGISTER
        // =========================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(
            string hoTen,
            DateTime? ngaySinh,
            string soDienThoai,
            string tenDangNhap,
            string matKhau,
            string xacNhanMatKhau)
        {
            // Kiểm tra thông tin bắt buộc
            if (string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            // Kiểm tra mật khẩu
            if (matKhau.Length < 6)
            {
                ViewBag.Loi = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }

            // Kiểm tra xác nhận mật khẩu
            if (matKhau != xacNhanMatKhau)
            {
                ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            // Kiểm tra tên đăng nhập
            bool daTonTai = _context.TaiKhoans
                .Any(t => t.TenDangNhap == tenDangNhap);

            if (daTonTai)
            {
                ViewBag.Loi = "Tên đăng nhập đã tồn tại.";
                return View();
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Tạo tài khoản
                var taiKhoan = new TaiKhoan
                {
                    TenDangNhap = tenDangNhap,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhau),
                    VaiTro = "BenhNhan"
                };

                _context.TaiKhoans.Add(taiKhoan);
                _context.SaveChanges();

                // Tạo hồ sơ bệnh nhân
                var benhNhan = new BenhNhan
                {
                    HoTen = hoTen,
                    NgaySinh = ngaySinh,
                    SoDienThoai = soDienThoai,
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                _context.BenhNhans.Add(benhNhan);
                _context.SaveChanges();

                // Xác nhận transaction
                transaction.Commit();

                return RedirectToAction("Login");
            }
            catch
            {
                transaction.Rollback();

                ViewBag.Loi = "Đăng ký không thành công. Vui lòng thử lại.";
                return View();
            }
        }

        // =========================
        // LOGIN
        // =========================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Loi =
                    "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";

                return View();
            }

            // =====================================================
            // 1. TÌM TÀI KHOẢN
            // =====================================================

            var taiKhoan = _context.TaiKhoans
                .FirstOrDefault(t => t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null ||
                !BCrypt.Net.BCrypt.Verify(
                    matKhau,
                    taiKhoan.MatKhau))
            {
                ViewBag.Loi =
                    "Sai tên đăng nhập hoặc mật khẩu.";

                return View();
            }


            // =====================================================
            // 2. LƯU THÔNG TIN ĐĂNG NHẬP
            // =====================================================

            HttpContext.Session.SetInt32(
                "MaTaiKhoan",
                taiKhoan.MaTaiKhoan);

            HttpContext.Session.SetString(
                "VaiTro",
                taiKhoan.VaiTro);


            // =====================================================
            // 3. LẤY THÔNG TIN NGƯỜI DÙNG
            // =====================================================

            var benhNhan = _context.BenhNhans
                .FirstOrDefault(
                    b => b.MaTaiKhoan == taiKhoan.MaTaiKhoan);

            if (benhNhan != null)
            {
                HttpContext.Session.SetString(
                    "HoTen",
                    benhNhan.HoTen);
            }


            // =====================================================
            // 4. ĐIỀU HƯỚNG THEO VAI TRÒ
            // =====================================================

            switch (taiKhoan.VaiTro)
            {
                // -------------------------------------------------
                // ADMIN
                // -------------------------------------------------

                case "QuanTriVien":

                    return RedirectToAction(
                        "Reports",
                        "Admin");


                // -------------------------------------------------
                // BÁC SĨ
                // -------------------------------------------------

                case "BacSi":

                    return RedirectToAction(
                        "Index",
                        "Doctor");


                // -------------------------------------------------
                // NHÂN VIÊN TIẾP NHẬN
                // -------------------------------------------------

                case "NhanVienTiepNhan":

                    return RedirectToAction(
                        "CheckIn",
                        "Reception");


                // -------------------------------------------------
                // BỆNH NHÂN
                // -------------------------------------------------

                case "BenhNhan":

                    return RedirectToAction(
                        "Index",
                        "Home");


                // -------------------------------------------------
                // KHÔNG XÁC ĐỊNH VAI TRÒ
                // -------------------------------------------------

                default:

                    HttpContext.Session.Clear();

                    ViewBag.Loi =
                        "Tài khoản chưa được phân quyền.";

                    return View();
            }
        }

        // =========================
        // LOGOUT
        // =========================

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}