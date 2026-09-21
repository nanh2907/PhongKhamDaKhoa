namespace PhongKhamDaKhoa.DTOs.Appointment
{
    public class ThongBaoDto
    {
        public int MaThongBao { get; set; }
        public int MaLichHen { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public string LoaiThongBao { get; set; } = string.Empty;
        public DateTime ThoiGianTao { get; set; }
    }
}
