namespace PhongKhamDaKhoa.DTOs.Appointment
{
    public class AppointmentDto
    {
        public int MaLichHen { get; set; }

        public int MaKhungGio { get; set; }

        public int MaBacSi { get; set; }

        public string TenBacSi { get; set; } = string.Empty;

        public string TenChuyenKhoa { get; set; } = string.Empty;

        public DateOnly NgayKham { get; set; }

        public TimeOnly GioBatDau { get; set; }

        public TimeOnly GioKetThuc { get; set; }

        public string TrangThai { get; set; } = string.Empty;

        public DateTime ThoiGianDat { get; set; }
    }
}
