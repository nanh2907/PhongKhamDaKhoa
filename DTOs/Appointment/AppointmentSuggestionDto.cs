namespace PhongKhamDaKhoa.DTOs.Appointment
{
    public class AppointmentSuggestionDto
    {
        public int MaKhungGio { get; set; }

        public int MaBacSi { get; set; }

        public string TenBacSi { get; set; } = "";

        public string TenChuyenKhoa { get; set; } = "";

        public DateOnly NgayKham { get; set; }

        public TimeOnly GioBatDau { get; set; }

        public TimeOnly GioKetThuc { get; set; }

        public decimal TyLeLapDay { get; set; }

        // Số chỗ
        public int SoSlotDaDat { get; set; }

        public int SoSlotToiDa { get; set; }
    }
}