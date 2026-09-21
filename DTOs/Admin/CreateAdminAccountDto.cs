namespace PhongKhamDaKhoa.DTOs.Admin
{
    public class CreateAdminAccountDto
    {
        public string TenDangNhap { get; set; } = "";

        public string MatKhau { get; set; } = "";

        public string VaiTro { get; set; } = "";

        public string HoTen { get; set; } = "";

        public string? SoDienThoai { get; set; }

        public int? MaChuyenKhoa { get; set; }

        public string? ChucDanhChuyenMon { get; set; }
    }
}
