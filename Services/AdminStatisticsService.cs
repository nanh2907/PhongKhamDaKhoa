using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.DTOs.Admin;

namespace PhongKhamDaKhoa.Services
{
    public class AdminStatisticsService
    {
        private readonly ApplicationDbContext _context;

        public AdminStatisticsService(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // TỔNG QUAN: tỷ lệ đặt lịch / hủy / no-show / hoàn thành
        // =========================================================
        public ThongKeTongQuanDto GetTongQuan(DateOnly tuNgay, DateOnly denNgay)
        {
            var lichHens = _context.LichHens
                .Include(l => l.KhungGio)
                .Where(l => l.KhungGio.NgayKham >= tuNgay && l.KhungGio.NgayKham <= denNgay)
                .ToList();

            int tongLichHen = lichHens.Count;
            int daHuy = lichHens.Count(l => l.TrangThai == "DaHuy");
            int khongDen = lichHens.Count(l => l.TrangThai == "KhongDenKham");
            int hoanThanh = lichHens.Count(l => l.TrangThai == "HoanThanh");
            int dangCho = lichHens.Count(l =>
                l.TrangThai == "DaDatLich" || l.TrangThai == "ChoKham" || l.TrangThai == "DangKham");

            var khungGios = _context.KhungGios
                .Where(k => k.NgayKham >= tuNgay && k.NgayKham <= denNgay)
                .ToList();

            int tongSlotMo = khungGios.Sum(k => k.SoSlotToiDa);
            int tongSlotDaDat = khungGios.Sum(k => k.SoSlotDaDat);

            return new ThongKeTongQuanDto
            {
                TongLichHen = tongLichHen,
                SoLuongDaHuy = daHuy,
                SoLuongKhongDen = khongDen,
                SoLuongHoanThanh = hoanThanh,
                SoLuongDangCho = dangCho,
                TyLeDatLich = tongSlotMo > 0 ? Math.Round((decimal)tongLichHen / tongSlotMo * 100, 1): 0,
                TyLeHuyLich = tongLichHen > 0 ? Math.Round((decimal)daHuy / tongLichHen * 100, 1) : 0,
                TyLeNoShow = tongLichHen > 0 ? Math.Round((decimal)khongDen / tongLichHen * 100, 1) : 0,
                TyLeHoanThanh = tongLichHen > 0 ? Math.Round((decimal)hoanThanh / tongLichHen * 100, 1) : 0,
                TongSlotMo = tongSlotMo,
                TongSlotDaDat = tongSlotDaDat
            };
        }

        // =========================================================
        // SỐ LƯỢNG ĐẶT LỊCH THEO KHUNG GIỜ KHÁM
        // Dùng vẽ biểu đồ cột
        // =========================================================
        public List<ThongKeTheoKhungGioDto> GetThongKeTheoKhungGio(
            DateOnly tuNgay,
            DateOnly denNgay)
        {
            return _context.LichHens
                .Include(l => l.KhungGio)
                .Where(l =>
                    l.KhungGio.NgayKham >= tuNgay &&
                    l.KhungGio.NgayKham <= denNgay)
                .ToList()
                .GroupBy(l => new
                {
                    l.KhungGio.GioBatDau,
                    l.KhungGio.GioKetThuc
                })
                .Select(g => new ThongKeTheoKhungGioDto
                {
                    GioBatDau = g.Key.GioBatDau,
                    GioKetThuc = g.Key.GioKetThuc,
                    SoLuongDat = g.Count()
                })
                .OrderBy(x => x.GioBatDau)
                .ToList();
        }

        // =========================================================
        // KHUNG GIỜ QUÁ TẢI (SẮP ĐẦY / ĐÃ ĐẦY) THEO NGÀY
        // =========================================================
        public List<KhungGioQuaTaiDto> GetKhungGioQuaTai(DateOnly ngay)
        {
            var cauHinh = _context.CauHinhHeThongs
                .OrderBy(c => c.MaCauHinh)
                .FirstOrDefault();

            decimal nguongCanhBao = cauHinh?.NguongCanhBao ?? 80m;

            var khungGios = _context.KhungGios
                .Include(k => k.BacSi)
                    .ThenInclude(b => b.ChuyenKhoa)
                .Where(k => k.NgayKham == ngay && k.SoSlotToiDa > 0)
                .ToList();

            return khungGios
                .Select(k => new
                {
                    KhungGio = k,
                    TyLeLapDay = Math.Round((decimal)k.SoSlotDaDat / k.SoSlotToiDa * 100, 1)
                })
                .Where(x => x.TyLeLapDay >= nguongCanhBao)
                .OrderByDescending(x => x.TyLeLapDay)
                .Select(x => new KhungGioQuaTaiDto
                {
                    MaKhungGio = x.KhungGio.MaKhungGio,
                    TenChuyenKhoa = x.KhungGio.BacSi?.ChuyenKhoa?.TenChuyenKhoa ?? "",
                    TenBacSi = x.KhungGio.BacSi?.HoTen ?? "",
                    GioBatDau = x.KhungGio.GioBatDau,
                    GioKetThuc = x.KhungGio.GioKetThuc,
                    SoSlotDaDat = x.KhungGio.SoSlotDaDat,
                    SoSlotToiDa = x.KhungGio.SoSlotToiDa,
                    TyLeLapDay = x.TyLeLapDay,
                    TrangThai = x.KhungGio.SoSlotDaDat >= x.KhungGio.SoSlotToiDa ? "DaDay" : "SapDay"
                })
                .ToList();
        }
    }
}