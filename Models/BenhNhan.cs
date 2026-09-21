namespace PhongKhamDaKhoa.Models
{
    public class BenhNhan
    {
        public int MaBenhNhan { get; set; }

        public required string HoTen { get; set; }           // NOT NULL

        public DateTime? NgaySinh { get; set; }               // NULL được phép

        public required string SoDienThoai { get; set; }     // NOT NULL

        public int MaTaiKhoan { get; set; }                   // FK → TAI_KHOAN, UNIQUE
        public TaiKhoan? TaiKhoan { get; set; }
    }
}
