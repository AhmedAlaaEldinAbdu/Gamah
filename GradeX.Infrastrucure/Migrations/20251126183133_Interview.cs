using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Interview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "JobAdvertisements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchesId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ApplicationsJobAdvertisements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationsJobAdvertisements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationsJobAdvertisements_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicationsJobAdvertisements_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Interviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolBranchesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupervisorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InterviewDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InterViewType = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Interviews_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Interviews_SchoolBranches_SchoolBranchesId",
                        column: x => x.SchoolBranchesId,
                        principalTable: "SchoolBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Interviews_Teachers_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Interviews_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisements_SchoolBranchesId",
                table: "JobAdvertisements",
                column: "SchoolBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsJobAdvertisements_JobAdvertisementId",
                table: "ApplicationsJobAdvertisements",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsJobAdvertisements_TeacherId",
                table: "ApplicationsJobAdvertisements",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_JobAdvertisementId",
                table: "Interviews",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_SchoolBranchesId",
                table: "Interviews",
                column: "SchoolBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_SupervisorId",
                table: "Interviews",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_TeacherId",
                table: "Interviews",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobAdvertisements_SchoolBranches_SchoolBranchesId",
                table: "JobAdvertisements",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobAdvertisements_SchoolBranches_SchoolBranchesId",
                table: "JobAdvertisements");

            migrationBuilder.DropTable(
                name: "ApplicationsJobAdvertisements");

            migrationBuilder.DropTable(
                name: "Interviews");

            migrationBuilder.DropIndex(
                name: "IX_JobAdvertisements_SchoolBranchesId",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "SchoolBranchesId",
                table: "JobAdvertisements");
        }
    }
}
