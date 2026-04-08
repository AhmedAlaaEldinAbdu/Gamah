using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addcustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Grades_GradeId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_InstallmentPlans_InstallmentPlanId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Installments_InstallmentId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_LKPaymentMethods_PaymentMethodId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SchoolBranches_SchoolBranchId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Students_StudentId",
                table: "Invoices");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Grades_GradeId",
                table: "Invoices",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_InstallmentPlans_InstallmentPlanId",
                table: "Invoices",
                column: "InstallmentPlanId",
                principalTable: "InstallmentPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Installments_InstallmentId",
                table: "Invoices",
                column: "InstallmentId",
                principalTable: "Installments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_LKPaymentMethods_PaymentMethodId",
                table: "Invoices",
                column: "PaymentMethodId",
                principalTable: "LKPaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SchoolBranches_SchoolBranchId",
                table: "Invoices",
                column: "SchoolBranchId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Students_StudentId",
                table: "Invoices",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Grades_GradeId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_InstallmentPlans_InstallmentPlanId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Installments_InstallmentId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_LKPaymentMethods_PaymentMethodId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SchoolBranches_SchoolBranchId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Students_StudentId",
                table: "Invoices");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Grades_GradeId",
                table: "Invoices",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_InstallmentPlans_InstallmentPlanId",
                table: "Invoices",
                column: "InstallmentPlanId",
                principalTable: "InstallmentPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Installments_InstallmentId",
                table: "Invoices",
                column: "InstallmentId",
                principalTable: "Installments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_LKPaymentMethods_PaymentMethodId",
                table: "Invoices",
                column: "PaymentMethodId",
                principalTable: "LKPaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SchoolBranches_SchoolBranchId",
                table: "Invoices",
                column: "SchoolBranchId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Students_StudentId",
                table: "Invoices",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
