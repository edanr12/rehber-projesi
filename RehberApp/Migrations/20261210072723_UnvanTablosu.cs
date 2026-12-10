using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehberApp.Migrations
{
    /// <inheritdoc />
    public partial class UnvanTablosu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kisiler_Birimler_BirimId",
                table: "Kisiler");

            migrationBuilder.AlterColumn<string>(
                name: "Unvan",
                table: "Kisiler",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "BirimId",
                table: "Kisiler",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<int>(
                name: "UnvanId",
                table: "Kisiler",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Unvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Unvanlar", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kisiler_UnvanId",
                table: "Kisiler",
                column: "UnvanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Kisiler_Birimler_BirimId",
                table: "Kisiler",
                column: "BirimId",
                principalTable: "Birimler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Kisiler_Unvanlar_UnvanId",
                table: "Kisiler",
                column: "UnvanId",
                principalTable: "Unvanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kisiler_Birimler_BirimId",
                table: "Kisiler");

            migrationBuilder.DropForeignKey(
                name: "FK_Kisiler_Unvanlar_UnvanId",
                table: "Kisiler");

            migrationBuilder.DropTable(
                name: "Unvanlar");

            migrationBuilder.DropIndex(
                name: "IX_Kisiler_UnvanId",
                table: "Kisiler");

            migrationBuilder.DropColumn(
                name: "UnvanId",
                table: "Kisiler");

            migrationBuilder.AlterColumn<string>(
                name: "Unvan",
                table: "Kisiler",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BirimId",
                table: "Kisiler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Kisiler_Birimler_BirimId",
                table: "Kisiler",
                column: "BirimId",
                principalTable: "Birimler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
