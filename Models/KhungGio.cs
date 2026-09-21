namespace PhongKhamDaKhoa.Models
{
    public class KhungGio
    {
        public int MaKhungGio { get; set; }

        public int MaBacSi { get; set; }                      // FK → BAC_SI, NOT NULL
        public BacSi? BacSi { get; set; }

        public DateOnly NgayKham { get; set; }                 // NOT NULL

        public TimeOnly GioBatDau { get; set; }                // NOT NULL

        public TimeOnly GioKetThuc { get; set; }               // NOT NULL

        public int SoSlotToiDa { get; set; }                   // NOT NULL, > 0

        public int SoSlotDaDat { get; set; } = 0;               // NOT NULL, mặc định 0

        public ICollection<LichHen> LichHens { get; set; }
    = new List<LichHen>();
    }
}
