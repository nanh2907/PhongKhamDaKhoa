namespace PhongKhamDaKhoa.DTOs.Admin
{
    public class AdminAccountDto
    {
        public int MaTaiKhoan { get; set; }

        public string TenDangNhap { get; set; } = "";

        public string HoTen { get; set; } = "";

        public string LoaiTaiKhoan { get; set; } = "";

        public string? SoDienThoai { get; set; }

        public string TrangThai { get; set; } = "Hoạt động";
    }
}
