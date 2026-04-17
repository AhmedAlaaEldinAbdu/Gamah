using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Customer_student : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoicePayments");

            migrationBuilder.DropColumn(
                name: "HomeworkDescriptionAr",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "Discount",
                table: "InvoiceItems");

            migrationBuilder.RenameColumn(
                name: "HomeworkNote",
                table: "Lessons",
                newName: "BookNote");

            migrationBuilder.RenameColumn(
                name: "HomeworkDescriptionEn",
                table: "Lessons",
                newName: "HomeworkDescription");

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "InvoiceItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchId",
                table: "Customers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                table: "Customers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_SchoolBranchId",
                table: "Customers",
                column: "SchoolBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_StudentId",
                table: "Customers",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_SchoolBranches_SchoolBranchId",
                table: "Customers",
                column: "SchoolBranchId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Students_StudentId",
                table: "Customers",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_SchoolBranches_SchoolBranchId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Students_StudentId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_SchoolBranchId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_StudentId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "SchoolBranchId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "HomeworkDescription",
                table: "Lessons",
                newName: "HomeworkDescriptionEn");

            migrationBuilder.RenameColumn(
                name: "BookNote",
                table: "Lessons",
                newName: "HomeworkNote");

            migrationBuilder.AddColumn<string>(
                name: "HomeworkDescriptionAr",
                table: "Lessons",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Discount",
                table: "InvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "InvoicePayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoicePayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoicePayments_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoicePayments_LKPaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "LKPaymentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoicePayments_InvoiceId",
                table: "InvoicePayments",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoicePayments_PaymentMethodId",
                table: "InvoicePayments",
                column: "PaymentMethodId");
        }
    }
}
