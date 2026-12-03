using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserSessionClass.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldToEmployee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmpRole",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmpRole",
                table: "Employees");
        }
    }
}
