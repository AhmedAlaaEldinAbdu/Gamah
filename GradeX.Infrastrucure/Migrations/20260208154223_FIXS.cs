using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FIXS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_MessageAtachments_Messages_MessageId",
            //    table: "MessageAtachments");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_Messages_SchoolBranches_SchoolBranchesId",
            //    table: "Messages");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_Messages_Students_StudentId",
            //    table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Students_StudentId",
                table: "Notes");

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentId",
                table: "Notes",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassroomId",
                table: "Notes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "Notes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SendType",
                table: "Notes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId",
                table: "Notes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentId",
                table: "Messages",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassroomId",
                table: "Messages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "Messages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SendType",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId",
                table: "Messages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MessageStudents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageStudents_Messages_MessageId",
                        column: x => x.MessageId,
                        principalTable: "Messages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessageStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NoteStudents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoteStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoteStudents_Notes_NoteId",
                        column: x => x.NoteId,
                        principalTable: "Notes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NoteStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notes_ClassroomId",
                table: "Notes",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_GradeId",
                table: "Notes",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_TeacherId",
                table: "Notes",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ClassroomId",
                table: "Messages",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_GradeId",
                table: "Messages",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_TeacherId",
                table: "Messages",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageStudents_MessageId",
                table: "MessageStudents",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageStudents_StudentId",
                table: "MessageStudents",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_NoteStudents_NoteId",
                table: "NoteStudents",
                column: "NoteId");

            migrationBuilder.CreateIndex(
                name: "IX_NoteStudents_StudentId",
                table: "NoteStudents",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageAtachments_Messages_MessageId",
                table: "MessageAtachments",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Classrooms_ClassroomId",
                table: "Messages",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Grades_GradeId",
                table: "Messages",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_SchoolBranches_SchoolBranchesId",
                table: "Messages",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Students_StudentId",
                table: "Messages",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Teachers_TeacherId",
                table: "Messages",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Classrooms_ClassroomId",
                table: "Notes",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Grades_GradeId",
                table: "Notes",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Students_StudentId",
                table: "Notes",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Teachers_TeacherId",
                table: "Notes",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessageAtachments_Messages_MessageId",
                table: "MessageAtachments");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Classrooms_ClassroomId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Grades_GradeId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_SchoolBranches_SchoolBranchesId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Students_StudentId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Teachers_TeacherId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Classrooms_ClassroomId",
                table: "Notes");

            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Grades_GradeId",
                table: "Notes");

            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Students_StudentId",
                table: "Notes");

            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Teachers_TeacherId",
                table: "Notes");

            migrationBuilder.DropTable(
                name: "MessageStudents");

            migrationBuilder.DropTable(
                name: "NoteStudents");

            migrationBuilder.DropIndex(
                name: "IX_Notes_ClassroomId",
                table: "Notes");

            migrationBuilder.DropIndex(
                name: "IX_Notes_GradeId",
                table: "Notes");

            migrationBuilder.DropIndex(
                name: "IX_Notes_TeacherId",
                table: "Notes");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ClassroomId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_GradeId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_TeacherId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "SendType",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "SendType",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "Messages");

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentId",
                table: "Notes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentId",
                table: "Messages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageAtachments_Messages_MessageId",
                table: "MessageAtachments",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_SchoolBranches_SchoolBranchesId",
                table: "Messages",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Students_StudentId",
                table: "Messages",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Students_StudentId",
                table: "Notes",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
