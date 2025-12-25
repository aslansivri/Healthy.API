using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Healthy.Core.Migrations
{
    /// <inheritdoc />
    public partial class v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UrunIcerik_Icerik_IcerikId1",
                table: "UrunIcerik");

            migrationBuilder.DropIndex(
                name: "IX_UrunIcerik_IcerikId1",
                table: "UrunIcerik");

            migrationBuilder.DropColumn(
                name: "IcerikId1",
                table: "UrunIcerik");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IcerikId1",
                table: "UrunIcerik",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UrunIcerik_IcerikId1",
                table: "UrunIcerik",
                column: "IcerikId1");

            migrationBuilder.AddForeignKey(
                name: "FK_UrunIcerik_Icerik_IcerikId1",
                table: "UrunIcerik",
                column: "IcerikId1",
                principalTable: "Icerik",
                principalColumn: "IcerikId");
        }
    }
}
