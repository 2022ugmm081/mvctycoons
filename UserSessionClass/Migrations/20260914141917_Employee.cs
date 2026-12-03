using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserSessionClass.Migrations
{
    /// <inheritdoc />
    public partial class Employee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmpId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpFName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpLName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpMob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpDob = table.Column<DateOnly>(type: "date", nullable: false),
                    EmpAge = table.Column<int>(type: "int", nullable: true),
                    EmpGender = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmpId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
