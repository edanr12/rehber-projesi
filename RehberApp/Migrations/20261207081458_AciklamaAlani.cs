using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehberApp.Migrations
{
    /// <inheritdoc />
    public partial class AciklamaAlani : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "Kisiler",
                type: "TEXT",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "Kisiler");
        }
    }
}
