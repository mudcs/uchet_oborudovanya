using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace postgreapp.Data.Migrations
{
    /// <inheritdoc />
    public partial class Manufacturer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManufacturerId",
                table: "Equipment",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_ManufacturerId",
                table: "Equipment",
                column: "ManufacturerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Employees_ManufacturerId",
                table: "Equipment",
                column: "ManufacturerId",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Employees_ManufacturerId",
                table: "Equipment");

            migrationBuilder.DropIndex(
                name: "IX_Equipment_ManufacturerId",
                table: "Equipment");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                table: "Equipment");
        }
    }
}
