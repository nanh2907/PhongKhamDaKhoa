using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.DTOs.Admin;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Services
{
    public class AdminAccountService
    {
        private readonly ApplicationDbContext _context;

        public AdminAccountService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<AdminAccountDto> GetAllAccounts()
        {
            var taiKhoans = _context.TaiKhoans
                .AsNoTracking()
                .ToList();

            var benhNhans = _context.BenhNhans
                .AsNoTracking()
                .ToDictionary(x => x.MaTaiKhoan);

            var bacSis = _context.BacSis
                .AsNoTracking()
                .ToDictionary(x => x.MaTaiKhoan);

            var nhanSus = _context.NhanSus
                .AsNoTracking()
                .ToDictionary(x => x.MaTaiKhoan);

            var result = new List<AdminAccountDto>();

            foreach (var taiKhoan in taiKhoans)
            {
                string hoTen = "";
                string? soDienThoai = null;
                string loaiTaiKhoan = "";
                string trangThai = "Hoạt động";

                // ============================
                // BỆNH NHÂN
                // ============================

                if (benhNhans.TryGetValue(
                    taiKhoan.MaTaiKhoan,
                    out var benhNhan))
                {
                    hoTen = benhNhan.HoTen;
                    soDienThoai = benhNhan.SoDienThoai;
                    loaiTaiKhoan = "Bệnh nhân";
                }

                // ============================
                // BÁC SĨ
                // ============================

                else if (bacSis.TryGetValue(
                    taiKhoan.MaTaiKhoan,
                    out var bacSi))
                {
                    hoTen = bacSi.HoTen;
                    soDienThoai = bacSi.SoDienThoai;
                    loaiTaiKhoan = "Bác sĩ";
                }

                // ============================
                // NHÂN SỰ
                // ============================

                else if (nhanSus.TryGetValue(
                    taiKhoan.MaTaiKhoan,
                    out var nhanSu))
                {
                    hoTen = nhanSu.HoTen;
                    loaiTaiKhoan = "Nhân sự";

                    trangThai = nhanSu.TrangThaiHoatDong
                        ? "Hoạt động"
                        : "Khóa";
                }

                // ============================
                // TÀI KHOẢN KHÔNG CÓ HỒ SƠ
                // ============================

                else
                {
                    hoTen = "(Chưa có hồ sơ)";
                    loaiTaiKhoan = taiKhoan.VaiTro;
                }

                result.Add(new AdminAccountDto
                {
                    MaTaiKhoan = taiKhoan.MaTaiKhoan,
                    TenDangNhap = taiKhoan.TenDangNhap,
                    HoTen = hoTen,
                    LoaiTaiKhoan = loaiTaiKhoan,
                    SoDienThoai = soDienThoai,
                    TrangThai = trangThai
                });
            }

            return result;


        }

        public void ChangePassword(
    int maTaiKhoan,
    string matKhauMoi)
        {
            var taiKhoan = _context.TaiKhoans
                .FirstOrDefault(x =>
                    x.MaTaiKhoan == maTaiKhoan);

            if (taiKhoan == null)
            {
                throw new Exception(
                    "Không tìm thấy tài khoản.");
            }

            // Hash mật khẩu mới
            taiKhoan.MatKhau =
                BCrypt.Net.BCrypt.HashPassword(matKhauMoi);

            _context.SaveChanges();
        }

        public void UpdateAccount(
    int maTaiKhoan,
    string hoTen,
    string? soDienThoai,
    string? matKhauMoi)
        {
            var taiKhoan = _context.TaiKhoans
                .FirstOrDefault(x =>
                    x.MaTaiKhoan == maTaiKhoan);

            if (taiKhoan == null)
                throw new Exception("Không tìm thấy tài khoản.");


            // =========================
            // CẬP NHẬT HỒ SƠ
            // =========================

            var benhNhan = _context.BenhNhans
                .FirstOrDefault(x =>
                    x.MaTaiKhoan == maTaiKhoan);

            if (benhNhan != null)
            {
                benhNhan.HoTen = hoTen;
                benhNhan.SoDienThoai = soDienThoai ?? "";
            }


            var bacSi = _context.BacSis
                .FirstOrDefault(x =>
                    x.MaTaiKhoan == maTaiKhoan);

            if (bacSi != null)
            {
                bacSi.HoTen = hoTen;
                bacSi.SoDienThoai = soDienThoai;
            }


            var nhanSu = _context.NhanSus
                .FirstOrDefault(x =>
                    x.MaTaiKhoan == maTaiKhoan);

            if (nhanSu != null)
            {
                nhanSu.HoTen = hoTen;
            }


            // =========================
            // ĐỔI MẬT KHẨU NẾU CÓ
            // =========================

            if (!string.IsNullOrWhiteSpace(matKhauMoi))
            {
                taiKhoan.MatKhau =
                    BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
            }


            _context.SaveChanges();
        }

        public AdminAccountDto? GetAccountById(int id)
        {
            return GetAllAccounts()
                .FirstOrDefault(x =>
                    x.MaTaiKhoan == id);
        }

        public bool CreateAccount(CreateAdminAccountDto dto, out string error)
        {
            error = "";

            // ============================
            // KIỂM TRA TÊN ĐĂNG NHẬP
            // ============================

            if (string.IsNullOrWhiteSpace(dto.TenDangNhap))
            {
                error = "Vui lòng nhập tên đăng nhập.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.MatKhau))
            {
                error = "Vui lòng nhập mật khẩu.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.VaiTro))
            {
                error = "Vui lòng chọn loại tài khoản.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.HoTen))
            {
                error = "Vui lòng nhập họ tên.";
                return false;
            }


            // ============================
            // KIỂM TRA USERNAME TRÙNG
            // ============================

            bool exists = _context.TaiKhoans
                .Any(x => x.TenDangNhap == dto.TenDangNhap);

            if (exists)
            {
                error = "Tên đăng nhập đã tồn tại.";
                return false;
            }


            // ============================
            // TẠO TÀI KHOẢN
            // ============================

            var taiKhoan = new TaiKhoan
            {
                TenDangNhap = dto.TenDangNhap,
                MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau),
                VaiTro = dto.VaiTro
            };

            _context.TaiKhoans.Add(taiKhoan);

            _context.SaveChanges();


            // ============================
            // TẠO HỒ SƠ
            // ============================

            if (dto.VaiTro == "BenhNhan")
            {
                var benhNhan = new BenhNhan
                {
                    HoTen = dto.HoTen,
                    SoDienThoai = dto.SoDienThoai ?? "",
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                _context.BenhNhans.Add(benhNhan);
            }


            else if (dto.VaiTro == "BacSi")
            {
                if (dto.MaChuyenKhoa == null)
                {
                    error = "Vui lòng chọn chuyên khoa.";

                    _context.TaiKhoans.Remove(taiKhoan);
                    _context.SaveChanges();

                    return false;
                }

                var bacSi = new BacSi
                {
                    HoTen = dto.HoTen,
                    SoDienThoai = dto.SoDienThoai,
                    MaChuyenKhoa = dto.MaChuyenKhoa.Value,
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                _context.BacSis.Add(bacSi);
            }


            else if (dto.VaiTro == "NhanVienTiepNhan")
            {
                if (string.IsNullOrWhiteSpace(dto.ChucDanhChuyenMon))
                {
                    error = "Vui lòng nhập chức danh chuyên môn.";

                    _context.TaiKhoans.Remove(taiKhoan);
                    _context.SaveChanges();

                    return false;
                }

                var nhanSu = new NhanSu
                {
                    HoTen = dto.HoTen,
                    ChucDanhChuyenMon = dto.ChucDanhChuyenMon,
                    TrangThaiHoatDong = true,
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                _context.NhanSus.Add(nhanSu);
            }


            else if (dto.VaiTro == "QuanTriVien")
            {
                // Admin không bắt buộc phải có hồ sơ
            }


            else
            {
                error = "Loại tài khoản không hợp lệ.";

                _context.TaiKhoans.Remove(taiKhoan);
                _context.SaveChanges();

                return false;
            }


            // ============================
            // LƯU HỒ SƠ
            // ============================

            _context.SaveChanges();

            return true;
        }

        public bool DeleteAccount(int maTaiKhoan, out string error)
        {
            error = "";

            // Tìm tài khoản
            var taiKhoan = _context.TaiKhoans
                .FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

            if (taiKhoan == null)
            {
                error = "Không tìm thấy tài khoản.";
                return false;
            }

            // Không cho xóa tài khoản quản trị viên
            if (taiKhoan.VaiTro == "QuanTriVien")
            {
                error = "Không thể xóa tài khoản quản trị viên.";
                return false;
            }

            try
            {
                // =====================================
                // TÌM HỒ SƠ BỆNH NHÂN
                // =====================================

                var benhNhan = _context.BenhNhans
                    .FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

                if (benhNhan != null)
                {
                    _context.BenhNhans.Remove(benhNhan);
                }


                // =====================================
                // TÌM HỒ SƠ BÁC SĨ
                // =====================================

                var bacSi = _context.BacSis
                    .FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

                if (bacSi != null)
                {
                    _context.BacSis.Remove(bacSi);
                }


                // =====================================
                // TÌM HỒ SƠ NHÂN SỰ
                // =====================================

                var nhanSu = _context.NhanSus
                    .FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

                if (nhanSu != null)
                {
                    _context.NhanSus.Remove(nhanSu);
                }


                // =====================================
                // XÓA TÀI KHOẢN
                // =====================================

                _context.TaiKhoans.Remove(taiKhoan);

                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                error = "Không thể xóa tài khoản: " + ex.Message;
                return false;
            }
        }
    }


}