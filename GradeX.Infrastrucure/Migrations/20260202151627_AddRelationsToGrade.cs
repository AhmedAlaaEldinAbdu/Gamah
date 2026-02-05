using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationsToGrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialStages");

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "SchoolTasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "Preparations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "AcademicCalendars",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MaterialGrades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    materialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialGrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialGrades_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialGrades_Materials_materialId",
                        column: x => x.materialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SchoolTasks_GradeId",
                table: "SchoolTasks",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Preparations_GradeId",
                table: "Preparations",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicCalendars_GradeId",
                table: "AcademicCalendars",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialGrades_GradeId",
                table: "MaterialGrades",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialGrades_materialId",
                table: "MaterialGrades",
                column: "materialId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicCalendars_Grades_GradeId",
                table: "AcademicCalendars",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Preparations_Grades_GradeId",
                table: "Preparations",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolTasks_Grades_GradeId",
                table: "SchoolTasks",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicCalendars_Grades_GradeId",
                table: "AcademicCalendars");

            migrationBuilder.DropForeignKey(
                name: "FK_Preparations_Grades_GradeId",
                table: "Preparations");

            migrationBuilder.DropForeignKey(
                name: "FK_SchoolTasks_Grades_GradeId",
                table: "SchoolTasks");

            migrationBuilder.DropTable(
                name: "MaterialGrades");

            migrationBuilder.DropIndex(
                name: "IX_SchoolTasks_GradeId",
                table: "SchoolTasks");

            migrationBuilder.DropIndex(
                name: "IX_Preparations_GradeId",
                table: "Preparations");

            migrationBuilder.DropIndex(
                name: "IX_AcademicCalendars_GradeId",
                table: "AcademicCalendars");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "SchoolTasks");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Preparations");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "AcademicCalendars");

            migrationBuilder.CreateTable(
                name: "MaterialStages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lKSchoolStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    materialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialStages_LKSchoolStages_lKSchoolStageId",
                        column: x => x.lKSchoolStageId,
                        principalTable: "LKSchoolStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialStages_Materials_materialId",
                        column: x => x.materialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialStages_lKSchoolStageId",
                table: "MaterialStages",
                column: "lKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialStages_materialId",
                table: "MaterialStages",
                column: "materialId");
        }
    }
}
