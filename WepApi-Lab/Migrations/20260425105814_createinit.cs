using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WepApi_Lab.Migrations
{
    /// <inheritdoc />
    public partial class createinit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    SSN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.SSN);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "SSN", "Address", "Age", "DateOfBirth", "ImageUrl", "Name" },
                values: new object[,]
                {
                    { 1, "Cairo - Nasr City", 21, new DateTime(2004, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://example.com/images/student1.jpg", "Mohamed" },
                    { 2, "Giza - Haram", 22, new DateTime(2003, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://example.com/images/student2.jpg", "Ahmed" },
                    { 3, "Alexandria - Smouha", 20, new DateTime(2005, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://example.com/images/student3.jpg", "Mahmoud" },
                    { 4, "Mansoura - Gehan Street", 22, new DateTime(2004, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://example.com/images/student4.jpg", "Abdullah" },
                    { 5, "Assiut - University Area", 19, new DateTime(2006, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://example.com/images/student5.jpg", "Yasser" },
                    { 6, "Tanta - Stadium", 22, new DateTime(2003, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://example.com/images/student6.jpg", "Omar" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
