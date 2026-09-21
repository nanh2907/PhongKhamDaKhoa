using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhongKhamDaKhoa.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CAU_HINH_HE_THONG",
                columns: table => new
                {
                    MaCauHinh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguongCanhBao = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 80.00m),
                    ThoiHanHuyToiThieu = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAU_HINH_HE_THONG", x => x.MaCauHinh);
                });

            migrationBuilder.CreateTable(
                name: "CHUYEN_KHOA",
                columns: table => new
                {
                    MaChuyenKhoa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuyenKhoa = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHUYEN_KHOA", x => x.MaChuyenKhoa);
                });

            migrationBuilder.CreateTable(
                name: "TAI_KHOAN",
                columns: table => new
                {
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAI_KHOAN", x => x.MaTaiKhoan);
                });

            migrationBuilder.CreateTable(
                name: "BAC_SI",
                columns: table => new
                {
                    MaBacSi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaChuyenKhoa = table.Column<int>(type: "int", nullable: false),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BAC_SI", x => x.MaBacSi);
                    table.ForeignKey(
                        name: "FK_BAC_SI_CHUYEN_KHOA_MaChuyenKhoa",
                        column: x => x.MaChuyenKhoa,
                        principalTable: "CHUYEN_KHOA",
                        principalColumn: "MaChuyenKhoa",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BAC_SI_TAI_KHOAN_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TAI_KHOAN",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BENH_NHAN",
                columns: table => new
                {
                    MaBenhNhan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BENH_NHAN", x => x.MaBenhNhan);
                    table.ForeignKey(
                        name: "FK_BENH_NHAN_TAI_KHOAN_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TAI_KHOAN",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NHAN_SU",
                columns: table => new
                {
                    MaNhanSu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChucDanhChuyenMon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThaiHoatDong = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHAN_SU", x => x.MaNhanSu);
                    table.ForeignKey(
                        name: "FK_NHAN_SU_TAI_KHOAN_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TAI_KHOAN",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KHUNG_GIO",
                columns: table => new
                {
                    MaKhungGio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBacSi = table.Column<int>(type: "int", nullable: false),
                    NgayKham = table.Column<DateOnly>(type: "date", nullable: false),
                    GioBatDau = table.Column<TimeOnly>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeOnly>(type: "time", nullable: false),
                    SoSlotToiDa = table.Column<int>(type: "int", nullable: false),
                    SoSlotDaDat = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KHUNG_GIO", x => x.MaKhungGio);
                    table.ForeignKey(
                        name: "FK_KHUNG_GIO_BAC_SI_MaBacSi",
                        column: x => x.MaBacSi,
                        principalTable: "BAC_SI",
                        principalColumn: "MaBacSi",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LICH_HEN",
                columns: table => new
                {
                    MaLichHen = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBenhNhan = table.Column<int>(type: "int", nullable: false),
                    MaKhungGio = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "DaDatLich"),
                    ThoiGianDat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LICH_HEN", x => x.MaLichHen);
                    table.ForeignKey(
                        name: "FK_LICH_HEN_BENH_NHAN_MaBenhNhan",
                        column: x => x.MaBenhNhan,
                        principalTable: "BENH_NHAN",
                        principalColumn: "MaBenhNhan",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LICH_HEN_KHUNG_GIO_MaKhungGio",
                        column: x => x.MaKhungGio,
                        principalTable: "KHUNG_GIO",
                        principalColumn: "MaKhungGio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "THONG_BAO",
                columns: table => new
                {
                    MaThongBao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLichHen = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiThongBao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THONG_BAO", x => x.MaThongBao);
                    table.ForeignKey(
                        name: "FK_THONG_BAO_LICH_HEN_MaLichHen",
                        column: x => x.MaLichHen,
                        principalTable: "LICH_HEN",
                        principalColumn: "MaLichHen",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BAC_SI_MaChuyenKhoa",
                table: "BAC_SI",
                column: "MaChuyenKhoa");

            migrationBuilder.CreateIndex(
                name: "IX_BAC_SI_MaTaiKhoan",
                table: "BAC_SI",
                column: "MaTaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BENH_NHAN_MaTaiKhoan",
                table: "BENH_NHAN",
                column: "MaTaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CHUYEN_KHOA_TenChuyenKhoa",
                table: "CHUYEN_KHOA",
                column: "TenChuyenKhoa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KHUNG_GIO_MaBacSi",
                table: "KHUNG_GIO",
                column: "MaBacSi");

            migrationBuilder.CreateIndex(
                name: "IX_LICH_HEN_MaBenhNhan",
                table: "LICH_HEN",
                column: "MaBenhNhan");

            migrationBuilder.CreateIndex(
                name: "IX_LICH_HEN_MaKhungGio",
                table: "LICH_HEN",
                column: "MaKhungGio");

            migrationBuilder.CreateIndex(
                name: "IX_NHAN_SU_MaTaiKhoan",
                table: "NHAN_SU",
                column: "MaTaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TAI_KHOAN_TenDangNhap",
                table: "TAI_KHOAN",
                column: "TenDangNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_THONG_BAO_MaLichHen",
                table: "THONG_BAO",
                column: "MaLichHen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CAU_HINH_HE_THONG");

            migrationBuilder.DropTable(
                name: "NHAN_SU");

            migrationBuilder.DropTable(
                name: "THONG_BAO");

            migrationBuilder.DropTable(
                name: "LICH_HEN");

            migrationBuilder.DropTable(
                name: "BENH_NHAN");

            migrationBuilder.DropTable(
                name: "KHUNG_GIO");

            migrationBuilder.DropTable(
                name: "BAC_SI");

            migrationBuilder.DropTable(
                name: "CHUYEN_KHOA");

            migrationBuilder.DropTable(
                name: "TAI_KHOAN");
        }
    }
}
