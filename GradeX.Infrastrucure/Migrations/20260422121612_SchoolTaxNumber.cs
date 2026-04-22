using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SchoolTaxNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "SchoolContracts");

            migrationBuilder.AddColumn<string>(
                name: "TaxNumber",
                table: "Schools",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "Schools");

            migrationBuilder.AddColumn<string>(
                name: "TaxNumber",
                table: "SchoolContracts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
