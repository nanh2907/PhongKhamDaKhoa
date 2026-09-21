namespace PhongKhamDaKhoa.DTOs.Admin
{
    public class ThongKeTongQuanDto
    {
        public int TongLichHen { get; set; }
        public int SoLuongDaHuy { get; set; }
        public int SoLuongKhongDen { get; set; }
        public int SoLuongHoanThanh { get; set; }
        public int SoLuongDangCho { get; set; }
        public decimal TyLeDatLich { get; set; }
        public decimal TyLeHuyLich { get; set; }
        public decimal TyLeNoShow { get; set; }
        public decimal TyLeHoanThanh { get; set; }
        public int TongSlotMo { get; set; }
        public int TongSlotDaDat { get; set; }
    }

    public class ThongKeTheoKhungGioDto
    {
        public TimeOnly GioBatDau { get; set; }

        public TimeOnly GioKetThuc { get; set; }

        public int SoLuongDat { get; set; }
    }

    public class KhungGioQuaTaiDto
    {
        public int MaKhungGio { get; set; }
        public string TenChuyenKhoa { get; set; } = string.Empty;
        public string TenBacSi { get; set; } = string.Empty;
        public TimeOnly GioBatDau { get; set; }
        public TimeOnly GioKetThuc { get; set; }
        public int SoSlotDaDat { get; set; }
        public int SoSlotToiDa { get; set; }
        public decimal TyLeLapDay { get; set; }
        public string TrangThai { get; set; } = string.Empty; // "DaDay" hoặc "SapDay"
    }
}