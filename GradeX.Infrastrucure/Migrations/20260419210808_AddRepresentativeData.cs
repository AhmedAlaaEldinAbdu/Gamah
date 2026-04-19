using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRepresentativeData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "ValueAddedtax",
                table: "SchoolContracts",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RepresentativeName",
                table: "SchoolContracts",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalAddress",
                table: "SchoolContracts",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AdministrativeFees",
                table: "SchoolContracts",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "SchoolContracts",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdentityType",
                table: "SchoolContracts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                table: "SchoolContracts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "NationalityId",
                table: "SchoolContracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "SchoolContracts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolContracts_NationalityId",
                table: "SchoolContracts",
                column: "NationalityId");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolContracts_LKCountries_NationalityId",
                table: "SchoolContracts",
                column: "NationalityId",
                principalTable: "LKCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolContracts_LKCountries_NationalityId",
                table: "SchoolContracts");

            migrationBuilder.DropIndex(
                name: "IX_SchoolContracts_NationalityId",
                table: "SchoolContracts");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "SchoolContracts");

            migrationBuilder.DropColumn(
                name: "IdentityType",
                table: "SchoolContracts");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "SchoolContracts");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                table: "SchoolContracts");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "SchoolContracts");

            migrationBuilder.AlterColumn<string>(
                name: "ValueAddedtax",
                table: "SchoolContracts",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RepresentativeName",
                table: "SchoolContracts",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalAddress",
                table: "SchoolContracts",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AdministrativeFees",
                table: "SchoolContracts",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }
    }
}
