using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditSchool : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolBranches_LKCountries_LKCountryId1",
                table: "SchoolBranches");

            migrationBuilder.DropForeignKey(
                name: "FK_Schools_AcademicSubSystems_AcademicSubSystemId",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_SchoolBranches_LKCountryId1",
                table: "SchoolBranches");

            migrationBuilder.DropColumn(
                name: "LKCountryId1",
                table: "SchoolBranches");

            migrationBuilder.RenameColumn(
                name: "phoneNumber",
                table: "Schools",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Schools",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "AcademicSubSystemId",
                table: "Schools",
                newName: "AcademicSystemId");

            migrationBuilder.RenameIndex(
                name: "IX_Schools_AcademicSubSystemId",
                table: "Schools",
                newName: "IX_Schools_AcademicSystemId");

            migrationBuilder.AlterColumn<Guid>(
                name: "ApplicationFeaturesId",
                table: "Schools",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "LKCountryId",
                table: "SchoolBranches",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolBranches_LKCountryId",
                table: "SchoolBranches",
                column: "LKCountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolBranches_LKCountries_LKCountryId",
                table: "SchoolBranches",
                column: "LKCountryId",
                principalTable: "LKCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_AcademicSystems_AcademicSystemId",
                table: "Schools",
                column: "AcademicSystemId",
                principalTable: "AcademicSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolBranches_LKCountries_LKCountryId",
                table: "SchoolBranches");

            migrationBuilder.DropForeignKey(
                name: "FK_Schools_AcademicSystems_AcademicSystemId",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_SchoolBranches_LKCountryId",
                table: "SchoolBranches");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Schools",
                newName: "phoneNumber");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Schools",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "AcademicSystemId",
                table: "Schools",
                newName: "AcademicSubSystemId");

            migrationBuilder.RenameIndex(
                name: "IX_Schools_AcademicSystemId",
                table: "Schools",
                newName: "IX_Schools_AcademicSubSystemId");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicationFeaturesId",
                table: "Schools",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "LKCountryId",
                table: "SchoolBranches",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "LKCountryId1",
                table: "SchoolBranches",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolBranches_LKCountryId1",
                table: "SchoolBranches",
                column: "LKCountryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolBranches_LKCountries_LKCountryId1",
                table: "SchoolBranches",
                column: "LKCountryId1",
                principalTable: "LKCountries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_AcademicSubSystems_AcademicSubSystemId",
                table: "Schools",
                column: "AcademicSubSystemId",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
