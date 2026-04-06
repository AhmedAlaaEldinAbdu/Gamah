using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class createRegistrationAnouncement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RegistrationAnouncementId",
                table: "Grades",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RegistrationAnouncements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationAnouncementStatus = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationAnouncements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Grades_RegistrationAnouncementId",
                table: "Grades",
                column: "RegistrationAnouncementId");

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_RegistrationAnouncements_RegistrationAnouncementId",
                table: "Grades",
                column: "RegistrationAnouncementId",
                principalTable: "RegistrationAnouncements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_RegistrationAnouncements_RegistrationAnouncementId",
                table: "Grades");

            migrationBuilder.DropTable(
                name: "RegistrationAnouncements");

            migrationBuilder.DropIndex(
                name: "IX_Grades_RegistrationAnouncementId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "RegistrationAnouncementId",
                table: "Grades");
        }
    }
}
