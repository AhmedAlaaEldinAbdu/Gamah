using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddParentContractEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContractNumber",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "IsSigned",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "SignedAt",
                table: "Parents");

            migrationBuilder.RenameColumn(
                name: "ContractPdfUrl",
                table: "Parents",
                newName: "ElectronicSignature");

            migrationBuilder.CreateTable(
                name: "ParentContracts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSigned = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractPdfUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParentContracts_Parents_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Parents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentContracts_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ParentContracts_ContractNumber",
                table: "ParentContracts",
                column: "ContractNumber",
                unique: true,
                filter: "[ContractNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ParentContracts_ParentId",
                table: "ParentContracts",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentContracts_StudentId",
                table: "ParentContracts",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ParentContracts");

            migrationBuilder.RenameColumn(
                name: "ElectronicSignature",
                table: "Parents",
                newName: "ContractPdfUrl");

            migrationBuilder.AddColumn<string>(
                name: "ContractNumber",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSigned",
                table: "Parents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedAt",
                table: "Parents",
                type: "datetime2",
                nullable: true);
        }
    }
}
