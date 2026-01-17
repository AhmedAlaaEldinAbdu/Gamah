using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixschool : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schools_AcademicSystems_AcademicSystemId",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_Schools_AcademicSystemId",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "AcademicSystemId",
                table: "Schools");

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBrancheId",
                table: "Classrooms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AcademicSubSystemSchools",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcademicSubSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicSubSystemSchools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcademicSubSystemSchools_AcademicSubSystems_AcademicSubSystemId",
                        column: x => x.AcademicSubSystemId,
                        principalTable: "AcademicSubSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicSubSystemSchools_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AcademicSystemSchools",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcademicSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicSystemSchools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcademicSystemSchools_AcademicSystems_AcademicSystemId",
                        column: x => x.AcademicSystemId,
                        principalTable: "AcademicSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicSystemSchools_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_SchoolBrancheId",
                table: "Classrooms",
                column: "SchoolBrancheId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSubSystemSchools_AcademicSubSystemId",
                table: "AcademicSubSystemSchools",
                column: "AcademicSubSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSubSystemSchools_SchoolId_AcademicSubSystemId",
                table: "AcademicSubSystemSchools",
                columns: new[] { "SchoolId", "AcademicSubSystemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSystemSchools_AcademicSystemId",
                table: "AcademicSystemSchools",
                column: "AcademicSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSystemSchools_SchoolId_AcademicSystemId",
                table: "AcademicSystemSchools",
                columns: new[] { "SchoolId", "AcademicSystemId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_SchoolBranches_SchoolBrancheId",
                table: "Classrooms",
                column: "SchoolBrancheId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_SchoolBranches_SchoolBrancheId",
                table: "Classrooms");

            migrationBuilder.DropTable(
                name: "AcademicSubSystemSchools");

            migrationBuilder.DropTable(
                name: "AcademicSystemSchools");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_SchoolBrancheId",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "SchoolBrancheId",
                table: "Classrooms");

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicSystemId",
                table: "Schools",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Schools_AcademicSystemId",
                table: "Schools",
                column: "AcademicSystemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_AcademicSystems_AcademicSystemId",
                table: "Schools",
                column: "AcademicSystemId",
                principalTable: "AcademicSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
