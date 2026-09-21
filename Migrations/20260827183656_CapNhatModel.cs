using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhongKhamDaKhoa.Migrations
{
    /// <inheritdoc />
    public partial class CapNhatModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KhungGioMaKhungGio",
                table: "LICH_HEN",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LICH_HEN_KhungGioMaKhungGio",
                table: "LICH_HEN",
                column: "KhungGioMaKhungGio");

            migrationBuilder.AddForeignKey(
                name: "FK_LICH_HEN_KHUNG_GIO_KhungGioMaKhungGio",
                table: "LICH_HEN",
                column: "KhungGioMaKhungGio",
                principalTable: "KHUNG_GIO",
                principalColumn: "MaKhungGio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LICH_HEN_KHUNG_GIO_KhungGioMaKhungGio",
                table: "LICH_HEN");

            migrationBuilder.DropIndex(
                name: "IX_LICH_HEN_KhungGioMaKhungGio",
                table: "LICH_HEN");

            migrationBuilder.DropColumn(
                name: "KhungGioMaKhungGio",
                table: "LICH_HEN");
        }
    }
}
