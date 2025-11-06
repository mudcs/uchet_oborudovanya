using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace postgreapp.Data.Migrations
{
    /// <inheritdoc />
    public partial class Assigmentcs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignment_Employees_EmployeeId",
                table: "Assignment");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignment_Equipment_EquipmentId",
                table: "Assignment");

            migrationBuilder.AlterColumn<int>(
                name: "EquipmentId",
                table: "Assignment",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "EmployeeId",
                table: "Assignment",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignment_Employees_EmployeeId",
                table: "Assignment",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignment_Equipment_EquipmentId",
                table: "Assignment",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignment_Employees_EmployeeId",
                table: "Assignment");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignment_Equipment_EquipmentId",
                table: "Assignment");

            migrationBuilder.AlterColumn<int>(
                name: "EquipmentId",
                table: "Assignment",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EmployeeId",
                table: "Assignment",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignment_Employees_EmployeeId",
                table: "Assignment",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignment_Equipment_EquipmentId",
                table: "Assignment",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
