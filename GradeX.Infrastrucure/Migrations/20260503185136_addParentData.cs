using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addParentData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContractNumber",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "IsSigned",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "SignedAt",
                table: "StudentApplications");

            migrationBuilder.RenameColumn(
                name: "ContractPdfUrl",
                table: "StudentApplications",
                newName: "FamilyCardPath");

            migrationBuilder.AddColumn<int>(
                name: "IdentityType",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractNumber",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractPdfUrl",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdentityType",
                table: "Parents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSigned",
                table: "Parents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "NationalityId",
                table: "Parents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedAt",
                table: "Parents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parents_NationalityId",
                table: "Parents",
                column: "NationalityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parents_LKCountries_NationalityId",
                table: "Parents",
                column: "NationalityId",
                principalTable: "LKCountries",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parents_LKCountries_NationalityId",
                table: "Parents");

            migrationBuilder.DropIndex(
                name: "IX_Parents_NationalityId",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "IdentityType",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ContractNumber",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "ContractPdfUrl",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "IdentityType",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "IsSigned",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "SignedAt",
                table: "Parents");

            migrationBuilder.RenameColumn(
                name: "FamilyCardPath",
                table: "StudentApplications",
                newName: "ContractPdfUrl");

            migrationBuilder.AddColumn<string>(
                name: "ContractNumber",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSigned",
                table: "StudentApplications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedAt",
                table: "StudentApplications",
                type: "datetime2",
                nullable: true);
        }
    }
}
