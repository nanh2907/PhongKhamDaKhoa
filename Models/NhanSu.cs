namespace PhongKhamDaKhoa.Models
{
    public class NhanSu
    {
        public int MaNhanSu { get; set; }

        public required string HoTen { get; set; }            // NOT NULL

        public required string ChucDanhChuyenMon { get; set; } // NOT NULL, VD: Nhân viên tiếp nhận, Quản trị viên

        public bool TrangThaiHoatDong { get; set; } = true;     // NOT NULL, mặc định TRUE

        public int MaTaiKhoan { get; set; }                     // FK → TAI_KHOAN, UNIQUE
        public TaiKhoan? TaiKhoan { get; set; }
    }
}
