using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehberApp.Migrations
{
    /// <inheritdoc />
    public partial class GuvenlikSorusu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Eposta",
                table: "Kullanicilar",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GuvenlikCevapHash",
                table: "Kullanicilar",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GuvenlikSorusu",
                table: "Kullanicilar",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Eposta",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "GuvenlikCevapHash",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "GuvenlikSorusu",
                table: "Kullanicilar");
        }
    }
}
