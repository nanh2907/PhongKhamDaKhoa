namespace PhongKhamDaKhoa.DTOs.Appointment
{
    public class AppointmentCheckResult
    {
        public bool Success { get; set; }

        public bool NeedSuggestion { get; set; }

        public bool IsFull { get; set; }

        public string Message { get; set; } = string.Empty;

        public int MaKhungGio { get; set; }

        public int MaBacSi { get; set; }

        public string TenBacSi { get; set; } = string.Empty;

        public string TenChuyenKhoa { get; set; } = string.Empty;

        public DateOnly NgayKham { get; set; }

        public TimeOnly GioBatDau { get; set; }

        public TimeOnly GioKetThuc { get; set; }

        public decimal TyLeLapDay { get; set; }

        public List<AppointmentSuggestionDto> Suggestions { get; set; }
            = new List<AppointmentSuggestionDto>();
    }
}
