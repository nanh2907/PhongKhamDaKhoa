namespace PhongKhamDaKhoa.Models
{
    public class BacSi
    {
        public int MaBacSi { get; set; }

        public required string HoTen { get; set; }           // NOT NULL

        public string? SoDienThoai { get; set; }              // NULL được phép

        public int MaChuyenKhoa { get; set; }                 // FK → CHUYEN_KHOA, NOT NULL
        public ChuyenKhoa? ChuyenKhoa { get; set; }

        public int MaTaiKhoan { get; set; }                   // FK → TAI_KHOAN, UNIQUE
        public TaiKhoan? TaiKhoan { get; set; }
    }
}
