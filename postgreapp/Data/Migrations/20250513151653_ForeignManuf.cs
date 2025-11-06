using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace postgreapp.Data.Migrations
{
    /// <inheritdoc />
    public partial class ForeignManuf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Employees_ManufacturerId",
                table: "Equipment");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Manufacturer_ManufacturerId",
                table: "Equipment",
                column: "ManufacturerId",
                principalTable: "Manufacturer",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Manufacturer_ManufacturerId",
                table: "Equipment");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Employees_ManufacturerId",
                table: "Equipment",
                column: "ManufacturerId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
