namespace PhongKhamDaKhoa.Models
{
    public class TaiKhoan
    {
        public int MaTaiKhoan { get; set; }

        public required string TenDangNhap { get; set; }   // NOT NULL, UNIQUE

        public required string MatKhau { get; set; }        // NOT NULL, đã băm (hash)

        public required string VaiTro { get; set; }          // NOT NULL: BenhNhan / NhanVienTiepNhan / BacSi / QuanTriVien
    }
}