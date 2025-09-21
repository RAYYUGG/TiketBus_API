using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SitiketAPI.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Jadwal",
                columns: table => new
                {
                    id_jadwal = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    kelas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    kota_asal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    kota_tujuan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tgl_keberangkatan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    jam_keberangkatan = table.Column<TimeSpan>(type: "time", nullable: false),
                    total_kursi = table.Column<int>(type: "int", nullable: false),
                    total_kursi_terjual = table.Column<int>(type: "int", nullable: false),
                    tarif = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    id_armada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    id_driver = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    username = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jadwal", x => x.id_jadwal);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Jadwal");
        }
    }
}
