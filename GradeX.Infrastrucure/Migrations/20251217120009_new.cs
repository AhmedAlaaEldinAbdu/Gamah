using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId",
                table: "StudentApplicationOffers");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationOffers_TuitionFeesPaidServices_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationPaidServices_Offers_OfferId",
                table: "StudentApplicationPaidServices");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplicationOffers_StudentApplicationId_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplicationOffers_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers");

            migrationBuilder.DropColumn(
                name: "TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers");

            migrationBuilder.RenameColumn(
                name: "OfferId",
                table: "StudentApplicationPaidServices",
                newName: "TuitionFeesPaidServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentApplicationPaidServices_StudentApplicationId_OfferId",
                table: "StudentApplicationPaidServices",
                newName: "IX_StudentApplicationPaidServices_StudentApplicationId_TuitionFeesPaidServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentApplicationPaidServices_OfferId",
                table: "StudentApplicationPaidServices",
                newName: "IX_StudentApplicationPaidServices_TuitionFeesPaidServiceId");

            migrationBuilder.AddColumn<string>(
                name: "EducationalCustodyPath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianIdentityPath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianName",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasPreviousSchool",
                table: "StudentApplications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LastEducationCertificatePath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousSchoolName",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RelationshipType",
                table: "StudentApplications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentPhotoPath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VaccinationCertificatePath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "OfferId",
                table: "StudentApplicationOffers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OfferId1",
                table: "StudentApplicationOffers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_OfferId1",
                table: "StudentApplicationOffers",
                column: "OfferId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_StudentApplicationId_OfferId",
                table: "StudentApplicationOffers",
                columns: new[] { "StudentApplicationId", "OfferId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId",
                table: "StudentApplicationOffers",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId1",
                table: "StudentApplicationOffers",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationPaidServices_TuitionFeesPaidServices_TuitionFeesPaidServiceId",
                table: "StudentApplicationPaidServices",
                column: "TuitionFeesPaidServiceId",
                principalTable: "TuitionFeesPaidServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId",
                table: "StudentApplicationOffers");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId1",
                table: "StudentApplicationOffers");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationPaidServices_TuitionFeesPaidServices_TuitionFeesPaidServiceId",
                table: "StudentApplicationPaidServices");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplicationOffers_OfferId1",
                table: "StudentApplicationOffers");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplicationOffers_StudentApplicationId_OfferId",
                table: "StudentApplicationOffers");

            migrationBuilder.DropColumn(
                name: "EducationalCustodyPath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "GuardianIdentityPath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "GuardianName",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "HasPreviousSchool",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "LastEducationCertificatePath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "PreviousSchoolName",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "RelationshipType",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "StudentPhotoPath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "VaccinationCertificatePath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "StudentApplicationOffers");

            migrationBuilder.RenameColumn(
                name: "TuitionFeesPaidServiceId",
                table: "StudentApplicationPaidServices",
                newName: "OfferId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentApplicationPaidServices_TuitionFeesPaidServiceId",
                table: "StudentApplicationPaidServices",
                newName: "IX_StudentApplicationPaidServices_OfferId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentApplicationPaidServices_StudentApplicationId_TuitionFeesPaidServiceId",
                table: "StudentApplicationPaidServices",
                newName: "IX_StudentApplicationPaidServices_StudentApplicationId_OfferId");

            migrationBuilder.AlterColumn<Guid>(
                name: "OfferId",
                table: "StudentApplicationOffers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_StudentApplicationId_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers",
                columns: new[] { "StudentApplicationId", "TuitionFeesPaidServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers",
                column: "TuitionFeesPaidServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId",
                table: "StudentApplicationOffers",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationOffers_TuitionFeesPaidServices_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers",
                column: "TuitionFeesPaidServiceId",
                principalTable: "TuitionFeesPaidServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationPaidServices_Offers_OfferId",
                table: "StudentApplicationPaidServices",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
