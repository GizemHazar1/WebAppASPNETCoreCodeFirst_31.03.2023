using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppASPNETCoreCodeFirst_31._03._2023.Migrations
{
    /// <inheritdoc />
    public partial class YeniOgrenciDuzeltme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentIDDeptID",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "DepartmentIDDeptID",
                table: "Students",
                newName: "DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Students_DepartmentIDDeptID",
                table: "Students",
                newName: "IX_Students_DepartmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentID",
                table: "Students",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentID",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "DepartmentID",
                table: "Students",
                newName: "DepartmentIDDeptID");

            migrationBuilder.RenameIndex(
                name: "IX_Students_DepartmentID",
                table: "Students",
                newName: "IX_Students_DepartmentIDDeptID");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentIDDeptID",
                table: "Students",
                column: "DepartmentIDDeptID",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
