namespace PhongKhamDaKhoa.Models
{
    public class ThongBao
    {
        public int MaThongBao { get; set; }

        public int MaLichHen { get; set; }                      // FK → LICH_HEN, NOT NULL
        public LichHen? LichHen { get; set; }

        public required string NoiDung { get; set; }            // NOT NULL

        // VD: XacNhanDatLich, ChoKham, KhongDen, HoanThanh, CanhBaoQuaTai
        public required string LoaiThongBao { get; set; }       // NOT NULL

        public DateTime ThoiGianTao { get; set; }                // NOT NULL
    }
}