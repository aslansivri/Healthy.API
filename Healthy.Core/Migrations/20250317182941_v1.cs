using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Healthy.Core.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategori",
                columns: table => new
                {
                    KategoriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategori", x => x.KategoriId);
                });

            migrationBuilder.CreateTable(
                name: "RiskDurumu",
                columns: table => new
                {
                    RiskDurumuId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskSeviyesi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskDurumu", x => x.RiskDurumuId);
                });

            migrationBuilder.CreateTable(
                name: "Uretici",
                columns: table => new
                {
                    UreticiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UreticiAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uretici", x => x.UreticiId);
                });

            migrationBuilder.CreateTable(
                name: "Uye",
                columns: table => new
                {
                    UyeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UyeAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UyeSoyadi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailAdresi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UyelikTipiId = table.Column<int>(type: "int", nullable: false),
                    UyelikTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UyeSifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uye", x => x.UyeId);
                });

            migrationBuilder.CreateTable(
                name: "Icerik",
                columns: table => new
                {
                    IcerikId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IcerikAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RiskDurumuId = table.Column<int>(type: "int", nullable: false),
                    IcerikBilgi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Icerik", x => x.IcerikId);
                    table.ForeignKey(
                        name: "FK_Icerik_RiskDurumu_RiskDurumuId",
                        column: x => x.RiskDurumuId,
                        principalTable: "RiskDurumu",
                        principalColumn: "RiskDurumuId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Urun",
                columns: table => new
                {
                    UrunId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KategoriId = table.Column<int>(type: "int", nullable: false),
                    UreticiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urun", x => x.UrunId);
                    table.ForeignKey(
                        name: "FK_Urun_Kategori_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategori",
                        principalColumn: "KategoriId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Urun_Uretici_UreticiId",
                        column: x => x.UreticiId,
                        principalTable: "Uretici",
                        principalColumn: "UreticiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UrunIcerik",
                columns: table => new
                {
                    UrunIcerikId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    IcerikId = table.Column<int>(type: "int", nullable: false),
                    IcerikId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunIcerik", x => x.UrunIcerikId);
                    table.ForeignKey(
                        name: "FK_UrunIcerik_Icerik_IcerikId",
                        column: x => x.IcerikId,
                        principalTable: "Icerik",
                        principalColumn: "IcerikId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UrunIcerik_Icerik_IcerikId1",
                        column: x => x.IcerikId1,
                        principalTable: "Icerik",
                        principalColumn: "IcerikId");
                    table.ForeignKey(
                        name: "FK_UrunIcerik_Urun_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urun",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Icerik_RiskDurumuId",
                table: "Icerik",
                column: "RiskDurumuId");

            migrationBuilder.CreateIndex(
                name: "IX_Urun_KategoriId",
                table: "Urun",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Urun_UreticiId",
                table: "Urun",
                column: "UreticiId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunIcerik_IcerikId",
                table: "UrunIcerik",
                column: "IcerikId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunIcerik_IcerikId1",
                table: "UrunIcerik",
                column: "IcerikId1");

            migrationBuilder.CreateIndex(
                name: "IX_UrunIcerik_UrunId",
                table: "UrunIcerik",
                column: "UrunId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UrunIcerik");

            migrationBuilder.DropTable(
                name: "Uye");

            migrationBuilder.DropTable(
                name: "Icerik");

            migrationBuilder.DropTable(
                name: "Urun");

            migrationBuilder.DropTable(
                name: "RiskDurumu");

            migrationBuilder.DropTable(
                name: "Kategori");

            migrationBuilder.DropTable(
                name: "Uretici");
        }
    }
}
