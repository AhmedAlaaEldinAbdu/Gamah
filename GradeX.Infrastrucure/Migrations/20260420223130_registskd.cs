using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class registskd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "RegistrationAdvertisements");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationAdvertisements_LKSchoolStageId",
                table: "RegistrationAdvertisements");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId",
                table: "RegistrationAdvertisements");

            migrationBuilder.CreateTable(
                name: "RegistrationAdvertisementSchoolStages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKSchoolStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegistrationAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationAdvertisementSchoolStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationAdvertisementSchoolStages_LKSchoolStages_LKSchoolStageId",
                        column: x => x.LKSchoolStageId,
                        principalTable: "LKSchoolStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationAdvertisementSchoolStages_RegistrationAdvertisements_RegistrationAdvertisementId",
                        column: x => x.RegistrationAdvertisementId,
                        principalTable: "RegistrationAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationAdvertisementSchoolStages_LKSchoolStageId",
                table: "RegistrationAdvertisementSchoolStages",
                column: "LKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationAdvertisementSchoolStages_RegistrationAdvertisementId",
                table: "RegistrationAdvertisementSchoolStages",
                column: "RegistrationAdvertisementId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrationAdvertisementSchoolStages");

            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId",
                table: "RegistrationAdvertisements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationAdvertisements_LKSchoolStageId",
                table: "RegistrationAdvertisements",
                column: "LKSchoolStageId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "RegistrationAdvertisements",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
