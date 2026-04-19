using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WithdrawalPeriods_SchoolContractId_Semester_WithdrawalTime",
                table: "WithdrawalPeriods");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalPeriods_SchoolContractId",
                table: "WithdrawalPeriods",
                column: "SchoolContractId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WithdrawalPeriods_SchoolContractId",
                table: "WithdrawalPeriods");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalPeriods_SchoolContractId_Semester_WithdrawalTime",
                table: "WithdrawalPeriods",
                columns: new[] { "SchoolContractId", "Semester", "WithdrawalTime" },
                unique: true);
        }
    }
}
