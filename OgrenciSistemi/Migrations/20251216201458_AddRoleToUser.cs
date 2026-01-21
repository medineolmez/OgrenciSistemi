using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "OgretmenId",
                table: "OgretmenOgrenciler",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OgrenciId",
                table: "OgretmenOgrenciler",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OgrenciId",
                table: "KocOgrenciler",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "KocId",
                table: "KocOgrenciler",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_OgretmenOgrenciler_OgrenciId",
                table: "OgretmenOgrenciler",
                column: "OgrenciId");

            migrationBuilder.CreateIndex(
                name: "IX_OgretmenOgrenciler_OgretmenId",
                table: "OgretmenOgrenciler",
                column: "OgretmenId");

            migrationBuilder.CreateIndex(
                name: "IX_KocOgrenciler_KocId",
                table: "KocOgrenciler",
                column: "KocId");

            migrationBuilder.CreateIndex(
                name: "IX_KocOgrenciler_OgrenciId",
                table: "KocOgrenciler",
                column: "OgrenciId");

            migrationBuilder.AddForeignKey(
                name: "FK_KocOgrenciler_AspNetUsers_KocId",
                table: "KocOgrenciler",
                column: "KocId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_KocOgrenciler_AspNetUsers_OgrenciId",
                table: "KocOgrenciler",
                column: "OgrenciId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_OgretmenOgrenciler_AspNetUsers_OgrenciId",
                table: "OgretmenOgrenciler",
                column: "OgrenciId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_OgretmenOgrenciler_AspNetUsers_OgretmenId",
                table: "OgretmenOgrenciler",
                column: "OgretmenId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KocOgrenciler_AspNetUsers_KocId",
                table: "KocOgrenciler");

            migrationBuilder.DropForeignKey(
                name: "FK_KocOgrenciler_AspNetUsers_OgrenciId",
                table: "KocOgrenciler");

            migrationBuilder.DropForeignKey(
                name: "FK_OgretmenOgrenciler_AspNetUsers_OgrenciId",
                table: "OgretmenOgrenciler");

            migrationBuilder.DropForeignKey(
                name: "FK_OgretmenOgrenciler_AspNetUsers_OgretmenId",
                table: "OgretmenOgrenciler");

            migrationBuilder.DropIndex(
                name: "IX_OgretmenOgrenciler_OgrenciId",
                table: "OgretmenOgrenciler");

            migrationBuilder.DropIndex(
                name: "IX_OgretmenOgrenciler_OgretmenId",
                table: "OgretmenOgrenciler");

            migrationBuilder.DropIndex(
                name: "IX_KocOgrenciler_KocId",
                table: "KocOgrenciler");

            migrationBuilder.DropIndex(
                name: "IX_KocOgrenciler_OgrenciId",
                table: "KocOgrenciler");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "OgretmenId",
                table: "OgretmenOgrenciler",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "OgrenciId",
                table: "OgretmenOgrenciler",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "OgrenciId",
                table: "KocOgrenciler",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "KocId",
                table: "KocOgrenciler",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
