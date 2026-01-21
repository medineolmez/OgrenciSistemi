using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciSistemi.Migrations
{
    /// <inheritdoc />
    public partial class DuelloVeMesajCascadeDuzeltildi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SenderId",
                table: "Messages",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ReceiverId",
                table: "Messages",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Duellolar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KocId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duellolar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Duellolar_AspNetUsers_KocId",
                        column: x => x.KocId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Duellolar_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DuelloKatilimlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuelloId = table.Column<int>(type: "int", nullable: false),
                    OgrenciId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GirisZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CikisZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToplamSureDakika = table.Column<int>(type: "int", nullable: false),
                    DogruSayisi = table.Column<int>(type: "int", nullable: false),
                    YanlisSayisi = table.Column<int>(type: "int", nullable: false),
                    KatildiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuelloKatilimlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuelloKatilimlar_AspNetUsers_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DuelloKatilimlar_Duellolar_DuelloId",
                        column: x => x.DuelloId,
                        principalTable: "Duellolar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceiverId",
                table: "Messages",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_DuelloKatilimlar_DuelloId",
                table: "DuelloKatilimlar",
                column: "DuelloId");

            migrationBuilder.CreateIndex(
                name: "IX_DuelloKatilimlar_OgrenciId",
                table: "DuelloKatilimlar",
                column: "OgrenciId");

            migrationBuilder.CreateIndex(
                name: "IX_Duellolar_DersId",
                table: "Duellolar",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_Duellolar_KocId",
                table: "Duellolar",
                column: "KocId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_AspNetUsers_ReceiverId",
                table: "Messages",
                column: "ReceiverId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_AspNetUsers_SenderId",
                table: "Messages",
                column: "SenderId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_AspNetUsers_ReceiverId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_AspNetUsers_SenderId",
                table: "Messages");

            migrationBuilder.DropTable(
                name: "DuelloKatilimlar");

            migrationBuilder.DropTable(
                name: "Duellolar");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ReceiverId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_SenderId",
                table: "Messages");

            migrationBuilder.AlterColumn<string>(
                name: "SenderId",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ReceiverId",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
