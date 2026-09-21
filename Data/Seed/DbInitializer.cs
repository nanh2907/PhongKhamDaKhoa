using Microsoft.EntityFrameworkCore;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Data.Seed
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // =========================================================
            // 1. ĐẢM BẢO DATABASE ĐÃ ĐƯỢC TẠO
            // =========================================================

            context.Database.Migrate();

            // =========================================================
            // 2. KIỂM TRA SEED ĐÃ CHẠY HAY CHƯA
            // =========================================================

            // Nếu đã có tài khoản seed_admin thì coi như Seeder đã chạy.
            // Không tạo dữ liệu trùng ở những lần chạy sau.
            if (context.TaiKhoans.Any(t => t.TenDangNhap == "seed_admin"))
            {
                return;
            }

            // =========================================================
            // 3. TẠO CHUYÊN KHOA
            // =========================================================

            string[] tenChuyenKhoas =
            {
                "Nội tổng quát",
                "Nhi",
                "Da liễu",
                "Tim mạch",
                "Tai Mũi Họng",
                "Mắt",
                "Răng Hàm Mặt",
                "Cơ xương khớp"
            };

            var chuyenKhoas = new List<ChuyenKhoa>();

            foreach (string ten in tenChuyenKhoas)
            {
                var chuyenKhoa = context.ChuyenKhoas
                    .FirstOrDefault(c => c.TenChuyenKhoa == ten);

                if (chuyenKhoa == null)
                {
                    chuyenKhoa = new ChuyenKhoa
                    {
                        TenChuyenKhoa = ten
                    };

                    context.ChuyenKhoas.Add(chuyenKhoa);
                    context.SaveChanges();
                }

                chuyenKhoas.Add(chuyenKhoa);
            }

            // =========================================================
            // 4. TẠO ADMIN
            // =========================================================

            var admin = new TaiKhoan
            {
                TenDangNhap = "seed_admin",
                MatKhau = BCrypt.Net.BCrypt.HashPassword("123456"),
                VaiTro = "QuanTriVien"
            };

            context.TaiKhoans.Add(admin);
            context.SaveChanges();

            // =========================================================
            // 5. TẠO 8 NHÂN SỰ
            // =========================================================

            var nhanSus = new List<NhanSu>();

            string[] tenNhanSus =
            {
                "Nguyễn Thị Lan",
                "Trần Thị Hoa",
                "Lê Văn Nam",
                "Phạm Thị Hương",
                "Hoàng Văn Minh",
                "Vũ Thị Mai",
                "Đặng Văn Long",
                "Bùi Thị Ngọc"
            };

            string[] chucDanh =
            {
                "Nhân viên tiếp nhận",
                "Nhân viên tiếp nhận",
                "Nhân viên tiếp nhận",
                "Nhân viên tiếp nhận",
                "Nhân viên tiếp nhận",
                "Nhân viên tiếp nhận",
                "Quản trị viên",
                "Quản trị viên"
            };

            for (int i = 0; i < tenNhanSus.Length; i++)
            {
                string username = $"seed_ns{i + 1:D2}";

                var taiKhoan = new TaiKhoan
                {
                    TenDangNhap = username,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword("123456"),
                    VaiTro = chucDanh[i] == "Quản trị viên"
                        ? "QuanTriVien"
                        : "NhanVienTiepNhan"
                };

                context.TaiKhoans.Add(taiKhoan);
                context.SaveChanges();

                var nhanSu = new NhanSu
                {
                    HoTen = tenNhanSus[i],
                    ChucDanhChuyenMon = chucDanh[i],
                    TrangThaiHoatDong = true,
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                context.NhanSus.Add(nhanSu);
                context.SaveChanges();

                nhanSus.Add(nhanSu);
            }

            // =========================================================
            // 6. TẠO 12 BÁC SĨ
            // =========================================================

            string[] tenBacSis =
            {
                "Nguyễn Văn An",
                "Trần Minh Tuấn",
                "Lê Hoàng Nam",
                "Phạm Quốc Bảo",
                "Võ Thanh Tùng",
                "Đặng Minh Khang",
                "Bùi Đức Anh",
                "Hoàng Quốc Việt",
                "Phan Thị Hạnh",
                "Nguyễn Thị Thu",
                "Trần Ngọc Anh",
                "Lê Thị Minh"
            };

            var bacSis = new List<BacSi>();

            for (int i = 0; i < tenBacSis.Length; i++)
            {
                string username = $"seed_bs{i + 1:D2}";

                var taiKhoan = new TaiKhoan
                {
                    TenDangNhap = username,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword("123456"),
                    VaiTro = "BacSi"
                };

                context.TaiKhoans.Add(taiKhoan);
                context.SaveChanges();

                var bacSi = new BacSi
                {
                    HoTen = tenBacSis[i],
                    SoDienThoai = $"091{1000000 + i}",
                    MaChuyenKhoa = chuyenKhoas[i % chuyenKhoas.Count].MaChuyenKhoa,
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                context.BacSis.Add(bacSi);
                context.SaveChanges();

                bacSis.Add(bacSi);
            }

            // =========================================================
            // 7. TẠO 50 BỆNH NHÂN
            // =========================================================

            var benhNhans = new List<BenhNhan>();

            string[] tenBenhNhan =
            {
                "Nguyễn Minh Anh",
                "Trần Gia Huy",
                "Lê Khánh Linh",
                "Phạm Minh Đức",
                "Hoàng Ngọc Mai",
                "Võ Thành Đạt",
                "Đặng Thảo Vy",
                "Bùi Quốc Khánh",
                "Phan Minh Khoa",
                "Nguyễn Thùy Dương"
            };

            for (int i = 1; i <= 50; i++)
            {
                string username = $"seed_bn{i:D2}";

                var taiKhoan = new TaiKhoan
                {
                    TenDangNhap = username,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword("123456"),
                    VaiTro = "BenhNhan"
                };

                context.TaiKhoans.Add(taiKhoan);
                context.SaveChanges();

                string hoTen;

                if (i <= tenBenhNhan.Length)
                {
                    hoTen = tenBenhNhan[i - 1];
                }
                else
                {
                    hoTen = $"Bệnh nhân Test {i:D2}";
                }

                var benhNhan = new BenhNhan
                {
                    HoTen = hoTen,
                    NgaySinh = new DateTime(
                        1985 + (i % 20),
                        (i % 12) + 1,
                        (i % 27) + 1),

                    SoDienThoai = $"090{100000 + i:D6}",
                    MaTaiKhoan = taiKhoan.MaTaiKhoan
                };

                context.BenhNhans.Add(benhNhan);
                context.SaveChanges();

                benhNhans.Add(benhNhan);
            }

            // =========================================================
            // 8. TẠO CẤU HÌNH HỆ THỐNG
            // =========================================================

            if (!context.CauHinhHeThongs.Any())
            {
                var cauHinh = new CauHinhHeThong
                {
                    NguongCanhBao = 80.00m,
                    ThoiHanHuyToiThieu = 24
                };

                context.CauHinhHeThongs.Add(cauHinh);
                context.SaveChanges();
            }

            // =========================================================
            // 9. TẠO KHUNG GIỜ TRONG 7 NGÀY
            // Mỗi khung giờ cách nhau 30 phút, tối đa 5 slot/khung
            // Giờ làm việc: 7:00 - 17:00, nghỉ trưa 12:00 - 13:30
            // =========================================================

            var khungGios = new List<KhungGio>();

            // =========================================================
            // 9. TẠO KHUNG GIỜ KHÁM
            //
            // 7 NGÀY LÀM VIỆC TIẾP THEO
            // - Không lấy hôm nay
            // - Không lấy thứ 7
            // - Không lấy chủ nhật
            // - Mỗi khung giờ cách nhau 30 phút
            // - Tối đa 5 slot / khung
            // - Giờ làm việc: 07:00 - 17:00
            // - Nghỉ trưa: 12:00 - 13:30
            // =========================================================

            


            // ---------------------------------------------------------
            // Bắt đầu từ ngày mai
            // ---------------------------------------------------------

            DateOnly ngayDangXet =
                DateOnly.FromDateTime(
                    DateTime.Today.AddDays(1));


            // ---------------------------------------------------------
            // Lấy đủ 7 ngày làm việc
            // ---------------------------------------------------------

            var danhSachNgayKham =
                new List<DateOnly>();


            while (danhSachNgayKham.Count < 7)
            {
                // Không lấy thứ 7
                // Không lấy chủ nhật

                if (ngayDangXet.DayOfWeek != DayOfWeek.Saturday &&
                    ngayDangXet.DayOfWeek != DayOfWeek.Sunday)
                {
                    danhSachNgayKham.Add(
                        ngayDangXet);
                }

                ngayDangXet =
                    ngayDangXet.AddDays(1);
            }


            // ---------------------------------------------------------
            // Giờ làm việc
            // ---------------------------------------------------------

            var gioBatDauLamViec =
                new TimeOnly(7, 0);

            var gioKetThucLamViec =
                new TimeOnly(17, 0);

            var gioNghiTruaBatDau =
                new TimeOnly(12, 0);

            var gioNghiTruaKetThuc =
                new TimeOnly(13, 30);


            // ---------------------------------------------------------
            // Tạo khung giờ cho từng bác sĩ
            // ---------------------------------------------------------

            foreach (var bacSi in bacSis)
            {
                foreach (var ngayKham in danhSachNgayKham)
                {
                    var gio =
                        gioBatDauLamViec;


                    while (gio < gioKetThucLamViec)
                    {
                        var gioKetThuc =
                            gio.AddMinutes(30);


                        // -------------------------------------------------
                        // Bỏ qua giờ nghỉ trưa
                        // -------------------------------------------------

                        bool trungGioNghi =
                            gio >= gioNghiTruaBatDau &&
                            gio < gioNghiTruaKetThuc;


                        if (!trungGioNghi)
                        {
                            var khungGio =
                                new KhungGio
                                {
                                    MaBacSi =
                                        bacSi.MaBacSi,

                                    NgayKham =
                                        ngayKham,

                                    GioBatDau =
                                        gio,

                                    GioKetThuc =
                                        gioKetThuc,

                                    SoSlotToiDa =
                                        5,

                                    SoSlotDaDat =
                                        0
                                };


                            context.KhungGios.Add(
                                khungGio);

                            khungGios.Add(
                                khungGio);
                        }


                        gio =
                            gio.AddMinutes(30);
                    }
                }
            }

            context.SaveChanges();

            // =========================================================
            // 10. TẠO 250 LỊCH HẸN
            // =========================================================

            var random = new Random(2026);

            int soLichHen = 250;

            for (int i = 0; i < soLichHen; i++)
            {
                // Chọn bệnh nhân
                var benhNhan =
                    benhNhans[random.Next(benhNhans.Count)];

                // Chọn khung giờ
                var khungGio =
                    khungGios[random.Next(khungGios.Count)];

                // Nếu khung giờ đã đầy thì tìm khung khác
                int soLanTim = 0;

                while (
                    khungGio.SoSlotDaDat >= khungGio.SoSlotToiDa &&
                    soLanTim < 100)
                {
                    khungGio =
                        khungGios[random.Next(khungGios.Count)];

                    soLanTim++;
                }

                // Nếu toàn bộ khung giờ đều đầy thì dừng
                if (khungGio.SoSlotDaDat >= khungGio.SoSlotToiDa)
                {
                    break;
                }

                // =====================================================
                // Xác định trạng thái lịch hẹn
                // =====================================================

                string trangThai;

                if (i < 150)
                {
                    trangThai = "DaDatLich";
                }
                else if (i < 180)
                {
                    trangThai = "ChoKham";
                }
                else if (i < 205)
                {
                    trangThai = "DangKham";
                }
                else if (i < 225)
                {
                    trangThai = "HoanThanh";
                }
                else if (i < 240)
                {
                    trangThai = "DaHuy";
                }
                else
                {
                    trangThai = "KhongDenKham";
                }

                // =====================================================
                // Thời gian đặt lịch
                // =====================================================

                DateTime thoiGianDat =
                    DateTime.Now.AddDays(-(i % 10));

                // =====================================================
                // Tạo lịch hẹn
                // =====================================================

                var lichHen = new LichHen
                {
                    MaBenhNhan = benhNhan.MaBenhNhan,
                    MaKhungGio = khungGio.MaKhungGio,
                    TrangThai = trangThai,
                    ThoiGianDat = thoiGianDat
                };

                context.LichHens.Add(lichHen);

                // Tăng số slot đã đặt
                khungGio.SoSlotDaDat++;
            }

            context.SaveChanges();

            // =========================================================
            // 11. TẠO THÔNG BÁO
            // =========================================================

            var lichHens =
                context.LichHens
                    .OrderBy(l => l.MaLichHen)
                    .ToList();

            foreach (var lichHen in lichHens)
            {
                string noiDung;
                string loaiThongBao;

                switch (lichHen.TrangThai)
                {
                    case "DaDatLich":

                        noiDung =
                            "Lịch hẹn của bạn đã được đặt thành công.";

                        loaiThongBao = "XacNhanDatLich";

                        break;

                    case "ChoKham":

                        noiDung =
                            "Bạn đã được xác nhận đến khám. Vui lòng chờ khám.";

                        loaiThongBao = "ChoKham";

                        break;

                    case "DangKham":

                        noiDung =
                            "Bạn đang được bác sĩ thực hiện khám.";

                        loaiThongBao = "ChoKham";

                        break;

                    case "HoanThanh":

                        noiDung =
                            "Lịch khám của bạn đã hoàn thành.";

                        loaiThongBao = "HoanThanh";

                        break;

                    case "DaHuy":

                        noiDung =
                            "Lịch hẹn của bạn đã được hủy.";

                        loaiThongBao = "DaHuy";

                        break;

                    case "KhongDenKham":

                        noiDung =
                            "Lịch hẹn được ghi nhận là không đến khám.";

                        loaiThongBao = "KhongDen";

                        break;

                    default:

                        noiDung =
                            "Thông báo về lịch hẹn.";

                        loaiThongBao = "XacNhanDatLich";

                        break;
                }

                var thongBao = new ThongBao
                {
                    MaLichHen = lichHen.MaLichHen,
                    NoiDung = noiDung,
                    LoaiThongBao = loaiThongBao,
                    ThoiGianTao = lichHen.ThoiGianDat
                };

                context.ThongBaos.Add(thongBao);
            }

            context.SaveChanges();

            // =========================================================
            // 12. HOÀN TẤT
            // =========================================================

            Console.WriteLine(
                "==============================================");

            Console.WriteLine(
                "SEEDER ĐÃ CHẠY THÀNH CÔNG!");

            Console.WriteLine(
                "==============================================");

            Console.WriteLine(
                "Admin: seed_admin / 123456");

            Console.WriteLine(
                "Bệnh nhân: seed_bn01 -> seed_bn50 / 123456");

            Console.WriteLine(
                "Bác sĩ: seed_bs01 -> seed_bs12 / 123456");

            Console.WriteLine(
                "Nhân sự: seed_ns01 -> seed_ns08 / 123456");

            Console.WriteLine(
                "Khung giờ: 7 ngày");

            Console.WriteLine(
                "Lịch hẹn: khoảng 250");

            Console.WriteLine(
                "==============================================");
        }


        public static void TaoLaiKhungGioVaLichHenThang7Thang9(
    ApplicationDbContext context,
    int soBacSiDung = 5,
    bool forceChayLai = false)
        {
            context.Database.Migrate();

            // =====================================================
            // KIỂM TRA ĐÃ CHẠY CHƯA
            // =====================================================

            bool daCoDuLieu = context.KhungGios
                .Any(k => k.NgayKham >= new DateOnly(2026, 7, 1)
                       && k.NgayKham <= new DateOnly(2026, 9, 30));

            if (daCoDuLieu && !forceChayLai)
            {
                Console.WriteLine("Dữ liệu khung giờ/lịch hẹn tháng 7-9 đã tồn tại, bỏ qua.");
                return;
            }

            // =====================================================
            // XÓA DỮ LIỆU CŨ
            // =====================================================

            context.ThongBaos.RemoveRange(context.ThongBaos);
            context.SaveChanges();

            context.LichHens.RemoveRange(context.LichHens);
            context.SaveChanges();

            context.KhungGios.RemoveRange(context.KhungGios);
            context.SaveChanges();

            // =====================================================
            // LẤY DỮ LIỆU CÓ SẴN, GIỚI HẠN SỐ BÁC SĨ DÙNG
            // =====================================================

            var bacSis = context.BacSis.Take(soBacSiDung).ToList();
            var benhNhans = context.BenhNhans.ToList();

            if (!bacSis.Any() || !benhNhans.Any())
            {
                Console.WriteLine("Chưa có bác sĩ hoặc bệnh nhân, hãy chạy Seed() trước.");
                return;
            }

            // =====================================================
            // DANH SÁCH NGÀY LÀM VIỆC 01/07 -> 30/09/2026
            // =====================================================

            var ngayBatDau = new DateOnly(2026, 7, 1);
            var ngayKetThuc = new DateOnly(2026, 9, 30);
            var homNay = DateOnly.FromDateTime(DateTime.Today);

            var danhSachNgayKham = new List<DateOnly>();

            for (var ngay = ngayBatDau; ngay <= ngayKetThuc; ngay = ngay.AddDays(1))
            {
                if (ngay.DayOfWeek == DayOfWeek.Saturday || ngay.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                danhSachNgayKham.Add(ngay);
            }

            // =====================================================
            // CẤU HÌNH GIỜ LÀM VIỆC
            // =====================================================

            var gioBatDauLamViec = new TimeOnly(7, 0);
            var gioKetThucLamViec = new TimeOnly(17, 0);
            var gioNghiTruaBatDau = new TimeOnly(12, 0);
            var gioNghiTruaKetThuc = new TimeOnly(13, 30);

            const int soSlotToiDa = 5;
            const int BATCH_SIZE = 500;

            var random = new Random(2026);

            int demKhungGio = 0;
            int demLichHen = 0;
            int demDatNguong = 0;

            var khungGioBatch = new List<KhungGio>();
            var lichHenBatch = new List<LichHen>();

            void FlushBatch()
            {
                if (khungGioBatch.Count == 0) return;

                context.KhungGios.AddRange(khungGioBatch);
                context.SaveChanges();

                context.LichHens.AddRange(lichHenBatch);
                context.SaveChanges();

                context.ChangeTracker.Clear();

                Console.WriteLine($"Đã lưu: {demKhungGio} khung giờ, {demLichHen} lịch hẹn...");

                khungGioBatch.Clear();
                lichHenBatch.Clear();
            }

            // =====================================================
            // TẠO KHUNG GIỜ + LỊCH HẸN
            // =====================================================

            foreach (var bacSi in bacSis)
            {
                foreach (var ngayKham in danhSachNgayKham)
                {
                    var gio = gioBatDauLamViec;

                    while (gio < gioKetThucLamViec)
                    {
                        var gioKetThuc = gio.AddMinutes(30);

                        bool trungGioNghi =
                            gio >= gioNghiTruaBatDau && gio < gioNghiTruaKetThuc;

                        if (!trungGioNghi)
                        {
                            bool laQuaKhu = ngayKham < homNay;

                            bool datNguong = random.NextDouble() < 0.45;

                            int soSlotDaDat = datNguong
                                ? random.Next(4, soSlotToiDa + 1)
                                : random.Next(1, 4);

                            if (datNguong) demDatNguong++;

                            var khungGio = new KhungGio
                            {
                                MaBacSi = bacSi.MaBacSi,
                                NgayKham = ngayKham,
                                GioBatDau = gio,
                                GioKetThuc = gioKetThuc,
                                SoSlotToiDa = soSlotToiDa,
                                SoSlotDaDat = soSlotDaDat
                            };

                            khungGioBatch.Add(khungGio);
                            demKhungGio++;

                            for (int i = 0; i < soSlotDaDat; i++)
                            {
                                var benhNhan = benhNhans[random.Next(benhNhans.Count)];

                                string trangThai;

                                if (laQuaKhu)
                                {
                                    double r = random.NextDouble();
                                    trangThai =
                                        r < 0.60 ? "HoanThanh" :
                                        r < 0.80 ? "DaHuy" :
                                                   "KhongDenKham";
                                }
                                else
                                {
                                    trangThai = "DaDatLich";
                                }

                                var thoiGianDat = laQuaKhu
                                    ? ngayKham.ToDateTime(gio).AddDays(-random.Next(1, 10))
                                    : DateTime.Now.AddDays(-random.Next(0, 5));

                                lichHenBatch.Add(new LichHen
                                {
                                    MaBenhNhan = benhNhan.MaBenhNhan,
                                    KhungGio = khungGio,
                                    TrangThai = trangThai,
                                    ThoiGianDat = thoiGianDat
                                });

                                demLichHen++;
                            }

                            if (khungGioBatch.Count >= BATCH_SIZE)
                            {
                                FlushBatch();
                            }
                        }

                        gio = gio.AddMinutes(30);
                    }
                }
            }

            FlushBatch();

            // =====================================================
            // KẾT QUẢ
            // =====================================================

            Console.WriteLine("==============================================");
            Console.WriteLine("ĐÃ TẠO LẠI KHUNG GIỜ + LỊCH HẸN THÁNG 7-9/2026!");
            Console.WriteLine("==============================================");
            Console.WriteLine($"Số bác sĩ dùng: {bacSis.Count}");
            Console.WriteLine($"Số ngày làm việc: {danhSachNgayKham.Count} ({ngayBatDau} -> {ngayKetThuc})");
            Console.WriteLine($"Tổng số khung giờ: {demKhungGio}");
            Console.WriteLine($"  - Đạt ngưỡng cảnh báo (>=80%): {demDatNguong}");
            Console.WriteLine($"  - Chưa đạt ngưỡng: {demKhungGio - demDatNguong}");
            Console.WriteLine($"Tổng số lịch hẹn: {demLichHen}");
            Console.WriteLine("==============================================");
        }
    }


}