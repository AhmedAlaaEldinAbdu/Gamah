using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixcls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ClassroomId",
                table: "Customers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "Customers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_ClassroomId",
                table: "Customers",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_GradeId",
                table: "Customers",
                column: "GradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Classrooms_ClassroomId",
                table: "Customers",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Grades_GradeId",
                table: "Customers",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Classrooms_ClassroomId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Grades_GradeId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_ClassroomId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_GradeId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Customers");
        }
    }
}
