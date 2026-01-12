using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace shopOnlineApi.Migrations
{
    /// <inheritdoc />
    public partial class komitkahiji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "userabsens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userabsens", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "absensis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserAbsenId = table.Column<int>(type: "int", nullable: false),
                    Tanggal = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    JamMasuk = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    JamKeluar = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RiwayatAbsensi = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_absensis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_absensis_userabsens_UserAbsenId",
                        column: x => x.UserAbsenId,
                        principalTable: "userabsens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "userabsens",
                columns: new[] { "Id", "PasswordHash", "Username" },
                values: new object[,]
                {
                    { 1, "Yusrina123", "Yusrina" },
                    { 2, "Sartika123", "Sartika" },
                    { 3, "Nina123", "Nina" },
                    { 4, "Fatimah123", "Fatimah" }
                });

            migrationBuilder.InsertData(
                table: "absensis",
                columns: new[] { "Id", "JamKeluar", "JamMasuk", "RiwayatAbsensi", "Status", "Tanggal", "UserAbsenId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Masuk | Keluar", "Hadir", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Local), 1 },
                    { 2, new DateTime(2026, 1, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Masuk | Keluar", "Hadir", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Local), 3 },
                    { 3, new DateTime(2026, 1, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Masuk | Keluar", "Hadir", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Local), 4 },
                    { 4, new DateTime(2026, 1, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Masuk | Keluar", "Hadir", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Local), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_absensis_UserAbsenId",
                table: "absensis",
                column: "UserAbsenId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "absensis");

            migrationBuilder.DropTable(
                name: "userabsens");
        }
    }
}
