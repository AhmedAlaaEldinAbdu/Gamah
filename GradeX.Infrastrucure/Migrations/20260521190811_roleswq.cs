using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class roleswq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "Permissions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "AspNetRoles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemDefined",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchId",
                table: "AspNetRoles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "AspNetRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_NormalizedName_SchoolBranchId",
                table: "AspNetRoles",
                columns: new[] { "NormalizedName", "SchoolBranchId" },
                unique: true,
                filter: "[NormalizedName] IS NOT NULL AND [SchoolBranchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_SchoolBranchId",
                table: "AspNetRoles",
                column: "SchoolBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoles_SchoolBranches_SchoolBranchId",
                table: "AspNetRoles",
                column: "SchoolBranchId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_SchoolBranches_SchoolBranchId",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_NormalizedName_SchoolBranchId",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_SchoolBranchId",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "IsSystemDefined",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "SchoolBranchId",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "AspNetRoles");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "AspNetRoles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
