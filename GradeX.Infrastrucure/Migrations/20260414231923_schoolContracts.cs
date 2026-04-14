using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class schoolContracts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SchoolContracts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<int>(type: "int", nullable: false),
                    CommercialRegister = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TaxNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NationalAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RepresentativeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RepresentativePosition = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RepresentativeDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsSigned = table.Column<bool>(type: "bit", nullable: false),
                    SignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolContracts_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolContracts_Parents_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Parents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolContracts_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolContracts_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalPeriods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Semester = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WithdrawalPeriodText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AdminFeeDiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    TotalFees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WithdrawalTime = table.Column<int>(type: "int", nullable: false),
                    SchoolContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalPeriods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WithdrawalPeriods_SchoolContracts_SchoolContractId",
                        column: x => x.SchoolContractId,
                        principalTable: "SchoolContracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SchoolContracts_InvoiceId",
                table: "SchoolContracts",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolContracts_ParentId",
                table: "SchoolContracts",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolContracts_SchoolId",
                table: "SchoolContracts",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolContracts_StudentId",
                table: "SchoolContracts",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalPeriods_SchoolContractId_Semester_WithdrawalTime",
                table: "WithdrawalPeriods",
                columns: new[] { "SchoolContractId", "Semester", "WithdrawalTime" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WithdrawalPeriods");

            migrationBuilder.DropTable(
                name: "SchoolContracts");
        }
    }
}
