




using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.DTOs.Appointment;
using PhongKhamDaKhoa.Models;
using System.Data;

namespace PhongKhamDaKhoa.Services
{
    public class AppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // 1. DANH SÁCH CHUYÊN KHOA
        // =========================================================

        public List<ChuyenKhoa> GetChuyenKhoas()
        {
            return _context.ChuyenKhoas
                .OrderBy(c => c.TenChuyenKhoa)
                .ToList();
        }


        // =========================================================
        // 2. DANH SÁCH BÁC SĨ THEO CHUYÊN KHOA
        // =========================================================

        public List<BacSi> GetBacSiTheoChuyenKhoa(
            int maChuyenKhoa)
        {
            return _context.BacSis
                .Where(b => b.MaChuyenKhoa == maChuyenKhoa)
                .OrderBy(b => b.HoTen)
                .ToList();
        }


        // =========================================================
        // 3. DANH SÁCH NGÀY CÓ LỊCH CỦA BÁC SĨ
        // =========================================================

        public List<DateOnly> GetNgayConLichCuaBacSi(int maBacSi)
        {
            // =====================================================
            // NGÀY BẮT ĐẦU
            // Không lấy hôm nay
            // Bắt đầu từ ngày mai
            // =====================================================

            var ngayBatDau =
                DateOnly.FromDateTime(DateTime.Today)
                    .AddDays(1);


            // =====================================================
            // LẤY 7 NGÀY LÀM VIỆC TIẾP THEO
            //
            // Không tính:
            // - Thứ 7
            // - Chủ nhật
            // =====================================================

            var danhSachNgayLamViec =
                new List<DateOnly>();


            var ngayDangXet =
                ngayBatDau;


            while (
                danhSachNgayLamViec.Count < 7)
            {
                if (
                    ngayDangXet.DayOfWeek !=
                        DayOfWeek.Saturday &&

                    ngayDangXet.DayOfWeek !=
                        DayOfWeek.Sunday)
                {
                    danhSachNgayLamViec.Add(
                        ngayDangXet);
                }


                ngayDangXet =
                    ngayDangXet.AddDays(1);
            }


            // =====================================================
            // LẤY CÁC NGÀY BÁC SĨ THỰC SỰ CÓ KHUNG GIỜ
            // =====================================================

            var ngayCoLich =
                _context.KhungGios
                    .Where(k =>
                        k.MaBacSi == maBacSi &&

                        danhSachNgayLamViec.Contains(
                            k.NgayKham))
                    .Select(k =>
                        k.NgayKham)
                    .Distinct()
                    .OrderBy(d =>
                        d)
                    .ToList();


            return ngayCoLich;
        }

        // =========================================================
        // 4. DANH SÁCH KHUNG GIỜ
        //
        // Chỉ trả giờ ra giao diện.
        // Không trả số slot đã đặt / số slot tối đa.
        // =========================================================

        public List<KhungGio> GetKhungGioTheoNgay(
            int maBacSi,
            DateOnly ngay)
        {
            return _context.KhungGios
                .Where(k =>
                    k.MaBacSi == maBacSi &&
                    k.NgayKham == ngay)
                .OrderBy(k => k.GioBatDau)
                .ToList();
        }


        // =========================================================
        // 5. KIỂM TRA KHUNG GIỜ
        //
        // Dùng cho bước:
        // Bệnh nhân chọn khung giờ
        //          ↓
        // Kiểm tra trùng lịch
        //          ↓
        // Kiểm tra slot
        //          ↓
        // Kiểm tra tỷ lệ lấp đầy
        // =========================================================

        public AppointmentCheckResult CheckAppointment(
            int maTaiKhoan,
            int maKhungGio)
        {
            // -----------------------------------------------------
            // Tìm bệnh nhân
            // -----------------------------------------------------

            var benhNhan = _context.BenhNhans
                .FirstOrDefault(b =>
                    b.MaTaiKhoan == maTaiKhoan);

            if (benhNhan == null)
            {
                return new AppointmentCheckResult
                {
                    Success = false,
                    Message =
                        "Không tìm thấy hồ sơ bệnh nhân."
                };
            }


            // -----------------------------------------------------
            // Tìm khung giờ
            // -----------------------------------------------------

            var khungGio = _context.KhungGios
                .Include(k => k.BacSi)
                .ThenInclude(b => b.ChuyenKhoa)
                .FirstOrDefault(k =>
                    k.MaKhungGio == maKhungGio);

            if (khungGio == null)
            {
                return new AppointmentCheckResult
                {
                    Success = false,
                    Message =
                        "Khung giờ không tồn tại."
                };
            }


            // -----------------------------------------------------
            // BR01
            // Khung giờ phải thuộc thời gian đăng ký hợp lệ
            // -----------------------------------------------------

            var homNay =
                DateOnly.FromDateTime(DateTime.Today);

            if (khungGio.NgayKham < homNay)
            {
                return new AppointmentCheckResult
                {
                    Success = false,
                    Message =
                        "Khung giờ này không còn mở đăng ký."
                };
            }


            // -----------------------------------------------------
            // BR03
            // Chống trùng lịch bệnh nhân
            //
            // Trùng chính xác MaKhungGio
            // -----------------------------------------------------

            bool daCoLichTrung =
                _context.LichHens.Any(l =>
                    l.MaBenhNhan == benhNhan.MaBenhNhan &&
                    l.MaKhungGio == maKhungGio &&
                    (
                        l.TrangThai == "DaDatLich" ||
                        l.TrangThai == "ChoKham"
                    ));

            if (daCoLichTrung)
            {
                return new AppointmentCheckResult
                {
                    Success = false,
                    NeedSuggestion = false,
                    IsFull = false,
                    Message =
                        "Bạn đã có lịch hẹn khác trong khung giờ này."
                };
            }


            // -----------------------------------------------------
            // BR04
            // Kiểm tra tỷ lệ lấp đầy
            // -----------------------------------------------------

            decimal tyLeLapDay = 0;

            if (khungGio.SoSlotToiDa > 0)
            {
                tyLeLapDay =
                    (decimal)khungGio.SoSlotDaDat
                    / khungGio.SoSlotToiDa
                    * 100;
            }


            // -----------------------------------------------------
            // Lấy ngưỡng cảnh báo BR06
            // -----------------------------------------------------

            var cauHinh =
                _context.CauHinhHeThongs
                .OrderBy(c => c.MaCauHinh)
                .FirstOrDefault();

            decimal nguongCanhBao =
                cauHinh?.NguongCanhBao ?? 80m;


            // -----------------------------------------------------
            // A3
            // KHUNG GIỜ ĐÃ ĐẦY
            // -----------------------------------------------------

            if (khungGio.SoSlotDaDat >=
                khungGio.SoSlotToiDa)
            {
                var suggestions =
                    GetSuggestedSlots(
                        khungGio,
                        maKhungGio);

                return new AppointmentCheckResult
                {
                    Success = false,

                    NeedSuggestion = true,

                    IsFull = true,

                    Message =
                        "Khung giờ này đã hết chỗ. " +
                        "Vui lòng chọn một khung giờ thay thế.",

                    MaKhungGio =
                        khungGio.MaKhungGio,

                    MaBacSi =
                        khungGio.MaBacSi,

                    TenBacSi =
                        khungGio.BacSi?.HoTen ?? "",

                    TenChuyenKhoa =
                        khungGio.BacSi?
                            .ChuyenKhoa?
                            .TenChuyenKhoa ?? "",

                    NgayKham =
                        khungGio.NgayKham,

                    GioBatDau =
                        khungGio.GioBatDau,

                    GioKetThuc =
                        khungGio.GioKetThuc,

                    TyLeLapDay =
                        tyLeLapDay,

                    Suggestions =
                        suggestions
                };
            }


            // -----------------------------------------------------
            // A2
            // ĐẠT NGƯỠNG CẢNH BÁO NHƯNG VẪN CÒN SLOT
            // -----------------------------------------------------

            if (tyLeLapDay >= nguongCanhBao)
            {
                var suggestions =
                    GetSuggestedSlots(
                        khungGio,
                        maKhungGio);

                return new AppointmentCheckResult
                {
                    Success = true,

                    NeedSuggestion = true,

                    IsFull = false,

                    Message =
                        "Khung giờ đang có lượng lịch đặt cao " +
                        "Bạn có thể giữ khung giờ này " +
                        "hoặc chọn khung giờ được gợi ý.",

                    MaKhungGio =
                        khungGio.MaKhungGio,

                    MaBacSi =
                        khungGio.MaBacSi,

                    TenBacSi =
                        khungGio.BacSi?.HoTen ?? "",

                    TenChuyenKhoa =
                        khungGio.BacSi?
                            .ChuyenKhoa?
                            .TenChuyenKhoa ?? "",

                    NgayKham =
                        khungGio.NgayKham,

                    GioBatDau =
                        khungGio.GioBatDau,

                    GioKetThuc =
                        khungGio.GioKetThuc,

                    TyLeLapDay =
                        tyLeLapDay,

                    Suggestions =
                        suggestions
                };
            }


            // -----------------------------------------------------
            // LUỒNG CHÍNH
            // CÒN CHỖ + CHƯA ĐẠT NGƯỠNG
            // -----------------------------------------------------

            return new AppointmentCheckResult
            {
                Success = true,

                NeedSuggestion = false,

                IsFull = false,

                Message =
                    "Khung giờ còn chỗ.",

                MaKhungGio =
                    khungGio.MaKhungGio,

                MaBacSi =
                    khungGio.MaBacSi,

                TenBacSi =
                    khungGio.BacSi?.HoTen ?? "",

                TenChuyenKhoa =
                    khungGio.BacSi?
                        .ChuyenKhoa?
                        .TenChuyenKhoa ?? "",

                NgayKham =
                    khungGio.NgayKham,

                GioBatDau =
                    khungGio.GioBatDau,

                GioKetThuc =
                    khungGio.GioKetThuc,

                TyLeLapDay =
                    tyLeLapDay
            };
        }


        // =========================================================
        // 6. GỢI Ý KHUNG GIỜ
        //
        // BR05 + BR08
        //
        // Quy tắc nghiệp vụ:
        //
        // - Bắt đầu từ NGÀY BỆNH NHÂN ĐANG CHỌN
        // - Bao gồm các khung giờ khác trong chính ngày đó
        // - Từ ngày được chọn đến 7 ngày tiếp theo
        // - Không lấy các ngày trước ngày được chọn
        // - Không lấy Thứ 7
        // - Không lấy Chủ nhật
        // - Cùng chuyên khoa
        // - Chỉ lấy khung giờ còn chỗ
        // - Tỷ lệ lấp đầy thấp nhất được ưu tiên trước
        // =========================================================

        private List<AppointmentSuggestionDto>
            GetSuggestedSlots(
                KhungGio selectedSlot,
                int maKhungGioDaChon)
        {
            // -----------------------------------------------------
            // 1. Lấy mã chuyên khoa
            // -----------------------------------------------------

            var maChuyenKhoa =
                selectedSlot.BacSi?.MaChuyenKhoa;

            if (maChuyenKhoa == null)
            {
                return new List<AppointmentSuggestionDto>();
            }


            // -----------------------------------------------------
            // 2. NGÀY BẮT ĐẦU
            //
            // Chính là ngày bệnh nhân đang chọn.
            //
            // Ví dụ:
            // Bệnh nhân chọn Thứ 5
            // → bắt đầu từ Thứ 5
            // -----------------------------------------------------

            var ngayBatDau =
                selectedSlot.NgayKham;


            // -----------------------------------------------------
            // 3. NGÀY KẾT THÚC
            //
            // Từ ngày được chọn đến 7 ngày tiếp theo.
            //
            // Ví dụ:
            // 21/08
            // →
            // 28/08
            // -----------------------------------------------------

            var ngayKetThuc =
                ngayBatDau.AddDays(7);


            // -----------------------------------------------------
            // 4. Lấy khung giờ
            // -----------------------------------------------------

            var slots =
                _context.KhungGios

                .Include(k => k.BacSi)
                    .ThenInclude(b => b.ChuyenKhoa)

                .Where(k =>

                    // Không lấy chính khung giờ bệnh nhân
                    // vừa chọn
                    k.MaKhungGio != maKhungGioDaChon &&

                    // Bắt đầu từ NGÀY BỆNH NHÂN CHỌN
                    k.NgayKham >= ngayBatDau &&

                    // Không vượt quá 7 ngày
                    k.NgayKham <= ngayKetThuc &&

                    // Phải có bác sĩ
                    k.BacSi != null &&

                    // Cùng chuyên khoa
                    k.BacSi.MaChuyenKhoa ==
                        maChuyenKhoa &&

                    // Phải còn chỗ
                    k.SoSlotDaDat <
                        k.SoSlotToiDa
                )

                .ToList();


            // -----------------------------------------------------
            // 5. Loại Thứ 7 và Chủ nhật
            // -----------------------------------------------------

            slots =
                slots
                .Where(k =>
                    k.NgayKham.DayOfWeek !=
                        DayOfWeek.Saturday &&

                    k.NgayKham.DayOfWeek !=
                        DayOfWeek.Sunday
                )
                .ToList();


            // -----------------------------------------------------
            // 6. Chuyển sang DTO
            // -----------------------------------------------------

            var result =
                slots

                .Select(k => new AppointmentSuggestionDto
                {
                    MaKhungGio =
                        k.MaKhungGio,

                    MaBacSi =
                        k.MaBacSi,

                    TenBacSi =
                        k.BacSi?.HoTen ?? "",

                    TenChuyenKhoa =
                        k.BacSi?
                            .ChuyenKhoa?
                            .TenChuyenKhoa ?? "",

                    NgayKham =
                        k.NgayKham,

                    GioBatDau =
                        k.GioBatDau,

                    GioKetThuc =
                        k.GioKetThuc,

                    TyLeLapDay =
                        k.SoSlotToiDa > 0
                            ? (decimal)k.SoSlotDaDat
                                / k.SoSlotToiDa
                                * 100
                            : 0,

                    // =========================================
                    // SỐ SLOT
                    // =========================================

                    SoSlotToiDa =
        k.SoSlotToiDa,

                    SoSlotDaDat =
        k.SoSlotDaDat
                })

                // -------------------------------------------------
                // 7. TỶ LỆ LẤP ĐẦY THẤP NHẤT TRƯỚC
                // -------------------------------------------------

                .OrderBy(x =>
                    x.TyLeLapDay)

                // Nếu tỷ lệ bằng nhau
                // → ngày gần hơn trước
                .ThenBy(x =>
                    x.NgayKham)

                // Nếu cùng ngày
                // → giờ sớm hơn trước
                .ThenBy(x =>
                    x.GioBatDau)

                .ToList();


            return result;
        }


        // =========================================================
        // 7. XÁC NHẬN ĐẶT LỊCH
        //
        // Bước 4 UC01
        //
        // Kiểm tra lại toàn bộ điều kiện trước khi INSERT.
        // =========================================================

        public (
    bool Success,
    string Message,
    AppointmentDto? Data
)
ConfirmAppointment(
    int maTaiKhoan,
    int maKhungGio)
        {
            var benhNhan = _context.BenhNhans
                .FirstOrDefault(b =>
                    b.MaTaiKhoan == maTaiKhoan);

            if (benhNhan == null)
            {
                return (
                    false,
                    "Không tìm thấy hồ sơ bệnh nhân.",
                    null
                );
            }

            using var transaction =
                _context.Database.BeginTransaction(
                    IsolationLevel.Serializable);

            try
            {
                // =====================================================
                // 1. LẤY LẠI KHUNG GIỜ
                // =====================================================

                var khungGio = _context.KhungGios
                    .Include(k => k.BacSi)
                    .ThenInclude(b => b.ChuyenKhoa)
                    .FirstOrDefault(k =>
                        k.MaKhungGio == maKhungGio);

                if (khungGio == null)
                {
                    return (
                        false,
                        "Khung giờ không tồn tại.",
                        null
                    );
                }


                // =====================================================
                // 2. KIỂM TRA KHUNG GIỜ CÒN HỢP LỆ
                // =====================================================

                var homNay =
                    DateOnly.FromDateTime(DateTime.Today);

                if (khungGio.NgayKham < homNay)
                {
                    return (
                        false,
                        "Khung giờ này không còn mở đăng ký.",
                        null
                    );
                }


                // =====================================================
                // 3. KIỂM TRA TRÙNG LỊCH
                // =====================================================

                bool daCoLichTrung =
                    _context.LichHens.Any(l =>
                        l.MaBenhNhan ==
                            benhNhan.MaBenhNhan &&

                        l.MaKhungGio ==
                            maKhungGio &&

                        (
                            l.TrangThai ==
                                "DaDatLich" ||

                            l.TrangThai ==
                                "ChoKham"
                        ));

                if (daCoLichTrung)
                {
                    return (
                        false,
                        "Bạn đã có lịch hẹn khác trong khung giờ này.",
                        null
                    );
                }


                // =====================================================
                // 4. KIỂM TRA SLOT
                // =====================================================

                if (khungGio.SoSlotDaDat >=
                    khungGio.SoSlotToiDa)
                {
                    return (
                        false,
                        "Khung giờ vừa được đặt đầy. " +
                        "Vui lòng chọn khung giờ khác.",
                        null
                    );
                }


                // =====================================================
                // 5. TẠO LỊCH HẸN
                // =====================================================

                var lichHen = new LichHen
                {
                    MaBenhNhan =
                        benhNhan.MaBenhNhan,

                    MaKhungGio =
                        khungGio.MaKhungGio,

                    TrangThai =
                        "DaDatLich",

                    ThoiGianDat =
                        DateTime.Now
                };

                _context.LichHens.Add(lichHen);


                // =====================================================
                // 6. TĂNG SỐ SLOT
                // =====================================================

                khungGio.SoSlotDaDat++;


                // =====================================================
                // 7. LƯU LỊCH HẸN
                // =====================================================

                _context.SaveChanges();


                // =====================================================
                // 8. TẠO THÔNG BÁO
                // =====================================================

                var thongBao = new ThongBao
                {
                    MaLichHen =
                        lichHen.MaLichHen,

                    NoiDung =
                        $"Lịch hẹn khám " +
                        $"{khungGio.BacSi?.ChuyenKhoa?.TenChuyenKhoa} " +
                        $"với BS. {khungGio.BacSi?.HoTen} " +
                        $"vào {khungGio.NgayKham:dd/MM/yyyy} " +
                        $"lúc {khungGio.GioBatDau:HH:mm} " +
                        $"đã được đặt thành công.",

                    LoaiThongBao =
                        "XacNhanDatLich",

                    ThoiGianTao =
                        DateTime.Now
                };

                _context.ThongBaos.Add(thongBao);

                _context.SaveChanges();


                // =====================================================
                // 9. KIỂM TRA TỶ LỆ LẤP ĐẦY SAU KHI ĐẶT
                // =====================================================

                decimal tyLeLapDayMoi = 0;

                if (khungGio.SoSlotToiDa > 0)
                {
                    tyLeLapDayMoi =
                        (decimal)khungGio.SoSlotDaDat
                        / khungGio.SoSlotToiDa
                        * 100;
                }


                var cauHinh =
                    _context.CauHinhHeThongs
                        .OrderBy(c =>
                            c.MaCauHinh)
                        .FirstOrDefault();

                decimal nguongCanhBao =
                    cauHinh?.NguongCanhBao
                    ?? 80m;


                // =====================================================
                // 10. CẢNH BÁO NẾU ĐẠT NGƯỠNG
                // =====================================================

                if (tyLeLapDayMoi >=
                    nguongCanhBao)
                {
                    // TODO:
                    // Sau này nếu có chức năng cảnh báo
                    // cho nhân viên / quản trị viên
                    // thì xử lý tại đây.
                }


                // =====================================================
                // 11. COMMIT DUY NHẤT
                // =====================================================

                transaction.Commit();


                // =====================================================
                // 12. TẠO DTO TRẢ VỀ
                // =====================================================

                var result = new AppointmentDto
                {
                    MaLichHen =
                        lichHen.MaLichHen,

                    MaKhungGio =
                        khungGio.MaKhungGio,

                    MaBacSi =
                        khungGio.MaBacSi,

                    TenBacSi =
                        khungGio.BacSi?.HoTen
                        ?? "",

                    TenChuyenKhoa =
                        khungGio.BacSi?
                            .ChuyenKhoa?
                            .TenChuyenKhoa
                        ?? "",

                    NgayKham =
                        khungGio.NgayKham,

                    GioBatDau =
                        khungGio.GioBatDau,

                    GioKetThuc =
                        khungGio.GioKetThuc,

                    TrangThai =
                        lichHen.TrangThai,

                    ThoiGianDat =
                        lichHen.ThoiGianDat
                };


                return (
                    true,
                    "Đặt lịch thành công.",
                    result
                );
            }
            catch (Exception)
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Transaction có thể đã hoàn tất.
                    // Không rollback lại lần nữa.
                }

                return (
                    false,
                    "Có lỗi xảy ra trong quá trình đặt lịch. " +
                    "Vui lòng thử lại.",
                    null
                );
            }
        }


        // =========================================================
        // 8. LẤY LỊCH HẸN CỦA BỆNH NHÂN
        // =========================================================

        public List<AppointmentDto>
            GetLichHenCuaBenhNhan(
                int maTaiKhoan)
        {
            var benhNhan =
                _context.BenhNhans
                .FirstOrDefault(b =>
                    b.MaTaiKhoan == maTaiKhoan);


            if (benhNhan == null)
            {
                return new List<AppointmentDto>();
            }


            return _context.LichHens

                .Include(l => l.KhungGio)
                    .ThenInclude(k => k.BacSi)
                        .ThenInclude(b =>
                            b.ChuyenKhoa)

                .Where(l =>
                    l.MaBenhNhan ==
                    benhNhan.MaBenhNhan)

                .OrderByDescending(l =>
                    l.ThoiGianDat)

                .ToList()

                .Select(l =>
                    new AppointmentDto
                    {
                        MaLichHen =
                            l.MaLichHen,

                        MaKhungGio =
                            l.MaKhungGio,

                        MaBacSi =
                            l.KhungGio.MaBacSi,

                        TenBacSi =
                            l.KhungGio.BacSi?
                                .HoTen ?? "",

                        TenChuyenKhoa =
                            l.KhungGio.BacSi?
                                .ChuyenKhoa?
                                .TenChuyenKhoa ?? "",

                        NgayKham =
                            l.KhungGio.NgayKham,

                        GioBatDau =
                            l.KhungGio.GioBatDau,

                        GioKetThuc =
                            l.KhungGio.GioKetThuc,

                        TrangThai =
                            l.TrangThai,

                        ThoiGianDat =
                            l.ThoiGianDat
                    })

                .ToList();
        }

        // =========================================================
// DANH SÁCH THÔNG BÁO CỦA BỆNH NHÂN
// =========================================================
public List<ThongBaoDto> GetThongBaoCuaBenhNhan(int maTaiKhoan)
{
    var benhNhan = _context.BenhNhans
        .FirstOrDefault(b => b.MaTaiKhoan == maTaiKhoan);

    if (benhNhan == null)
    {
        return new List<ThongBaoDto>();
    }

    return _context.ThongBaos
        .Include(t => t.LichHen)
        .Where(t => t.LichHen.MaBenhNhan == benhNhan.MaBenhNhan)
        .OrderByDescending(t => t.ThoiGianTao)
        .Select(t => new ThongBaoDto
        {
            MaThongBao = t.MaThongBao,
            MaLichHen = t.MaLichHen,
            NoiDung = t.NoiDung,
            LoaiThongBao = t.LoaiThongBao,
            ThoiGianTao = t.ThoiGianTao
        })
        .ToList();
}


        // =========================================================
        // 9. HỦY LỊCH
        // =========================================================

        public (
            bool Success,
            string Message
        )
        HuyLichHen(
            int maTaiKhoan,
            int maLichHen)
        {
            var benhNhan =
                _context.BenhNhans
                .FirstOrDefault(b =>
                    b.MaTaiKhoan == maTaiKhoan);


            if (benhNhan == null)
            {
                return (
                    false,
                    "Không tìm thấy hồ sơ bệnh nhân."
                );
            }


            var lichHen =
    _context.LichHens
    .Include(l =>
        l.KhungGio)
        .ThenInclude(k =>
            k.BacSi)
        .ThenInclude(b =>
            b.ChuyenKhoa)
    .FirstOrDefault(l =>
        l.MaLichHen == maLichHen &&
        l.MaBenhNhan == benhNhan.MaBenhNhan);


            if (lichHen == null)
            {
                return (
                    false,
                    "Không tìm thấy lịch hẹn."
                );
            }


            if (
                lichHen.TrangThai !=
                    "DaDatLich" &&

                lichHen.TrangThai !=
                    "ChoKham"
            )
            {
                return (
                    false,
                    "Lịch hẹn này không thể hủy ở trạng thái hiện tại."
                );
            }


            // -----------------------------------------------------
            // Thời hạn hủy
            // -----------------------------------------------------

            var cauHinh =
                _context.CauHinhHeThongs
                .OrderBy(c =>
                    c.MaCauHinh)
                .FirstOrDefault();


            int thoiHanHuyGio =
                cauHinh?.ThoiHanHuyToiThieu
                ?? 24;


            var thoiGianKham =
                lichHen.KhungGio.NgayKham
                    .ToDateTime(
                        lichHen.KhungGio.GioBatDau);


            if (
                thoiGianKham <=
                DateTime.Now.AddHours(
                    thoiHanHuyGio))
            {
                return (
                    false,
                    $"Chỉ có thể hủy lịch trước giờ khám ít nhất {thoiHanHuyGio} giờ."
                );
            }


            using var transaction =
                _context.Database.BeginTransaction();


            try
            {
                // =====================================================
                // 1. ĐỔI TRẠNG THÁI LỊCH HẸN
                // =====================================================

                lichHen.TrangThai =
                    "DaHuy";


                // =====================================================
                // 2. TRẢ LẠI SLOT
                // =====================================================

                if (
                    lichHen.KhungGio
                        .SoSlotDaDat > 0)
                {
                    lichHen.KhungGio
                        .SoSlotDaDat--;
                }


                // =====================================================
                // 3. TẠO THÔNG BÁO HỦY LỊCH
                // =====================================================

                var thongBao =
                    new ThongBao
                    {
                        MaLichHen =
                            lichHen.MaLichHen,

                        NoiDung =
                            $"Lịch hẹn khám " +
                            $"{lichHen.KhungGio.BacSi?.ChuyenKhoa?.TenChuyenKhoa} " +
                            $"với BS. " +
                            $"{lichHen.KhungGio.BacSi?.HoTen} " +
                            $"vào " +
                            $"{lichHen.KhungGio.NgayKham:dd/MM/yyyy} " +
                            $"lúc " +
                            $"{lichHen.KhungGio.GioBatDau:HH:mm} " +
                            $"đã được hủy.",

                        LoaiThongBao =
                            "HuyLich",

                        ThoiGianTao =
                            DateTime.Now
                    };


                _context.ThongBaos.Add(
                    thongBao);


                // =====================================================
                // 4. LƯU TẤT CẢ
                // =====================================================

                _context.SaveChanges();


                // =====================================================
                // 5. COMMIT
                // =====================================================

                transaction.Commit();


                return (
                    true,
                    "Hủy lịch hẹn thành công."
                );
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                }

                return (
                    false,
                    "Có lỗi xảy ra khi hủy lịch. Vui lòng thử lại."
                );
            }
        }
    }
}