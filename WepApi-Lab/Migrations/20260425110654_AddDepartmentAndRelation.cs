using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WepApi_Lab.Migrations
{
    /// <inheritdoc />
    public partial class AddDepartmentAndRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentNumber",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Number = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Number);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Number", "Location", "Name" },
                values: new object[,]
                {
                    { 1, "Building A", "Computer Science" },
                    { 2, "Building B", "Information Systems" },
                    { 3, "Building C", "Artificial Intelligence" }
                });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "SSN",
                keyValue: 1,
                column: "DepartmentNumber",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "SSN",
                keyValue: 2,
                column: "DepartmentNumber",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "SSN",
                keyValue: 3,
                column: "DepartmentNumber",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "SSN",
                keyValue: 4,
                column: "DepartmentNumber",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "SSN",
                keyValue: 5,
                column: "DepartmentNumber",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "SSN",
                keyValue: 6,
                column: "DepartmentNumber",
                value: 3);

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentNumber",
                table: "Students",
                column: "DepartmentNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentNumber",
                table: "Students",
                column: "DepartmentNumber",
                principalTable: "Departments",
                principalColumn: "Number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentNumber",
                table: "Students");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Students_DepartmentNumber",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DepartmentNumber",
                table: "Students");
        }
    }
}
