namespace PhongKhamDaKhoa.DTOs.Reception
{
    public class LichHenCheckInDto
    {
        public int MaLichHen { get; set; }
        public TimeOnly GioBatDau { get; set; }
        public TimeOnly GioKetThuc { get; set; }
        public string TenBenhNhan { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? TenChuyenKhoa { get; set; }
        public string? TenBacSi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }
}