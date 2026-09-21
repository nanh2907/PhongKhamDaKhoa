namespace PhongKhamDaKhoa.Models
{
    public class LichHen
    {
        public int MaLichHen { get; set; }

        public int MaBenhNhan { get; set; }                    // FK → BENH_NHAN, NOT NULL
        public BenhNhan? BenhNhan { get; set; }

        public int MaKhungGio { get; set; }                    // FK → KHUNG_GIO, NOT NULL
        public KhungGio? KhungGio { get; set; }

        // DaDatLich / ChoKham / DangKham / HoanThanh / DaHuy / KhongDenKham
        public string TrangThai { get; set; } = "DaDatLich";   // NOT NULL, mặc định DaDatLich

        public DateTime ThoiGianDat { get; set; }               // NOT NULL
    }
}