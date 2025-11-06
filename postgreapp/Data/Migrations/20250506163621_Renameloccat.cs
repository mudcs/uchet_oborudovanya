using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace postgreapp.Data.Migrations
{
    /// <inheritdoc />
    public partial class Renameloccat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Location",
                table: "Equipment",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "Equipment",
                newName: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_CategoryId",
                table: "Equipment",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_LocationId",
                table: "Equipment",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Category_CategoryId",
                table: "Equipment",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Location_LocationId",
                table: "Equipment",
                column: "LocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Category_CategoryId",
                table: "Equipment");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Location_LocationId",
                table: "Equipment");

            migrationBuilder.DropIndex(
                name: "IX_Equipment_CategoryId",
                table: "Equipment");

            migrationBuilder.DropIndex(
                name: "IX_Equipment_LocationId",
                table: "Equipment");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Equipment",
                newName: "Location");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Equipment",
                newName: "Category");
        }
    }
}
