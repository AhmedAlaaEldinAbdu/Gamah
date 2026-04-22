using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class adwsgp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchesId",
                table: "RegistrationAdvertisements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationAdvertisements_SchoolBranchesId",
                table: "RegistrationAdvertisements",
                column: "SchoolBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_SchoolBranchesId",
                table: "Materials",
                column: "SchoolBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_SchoolBranchesId",
                table: "Books",
                column: "SchoolBranchesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_SchoolBranches_SchoolBranchesId",
                table: "Books",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Materials_SchoolBranches_SchoolBranchesId",
                table: "Materials",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationAdvertisements_SchoolBranches_SchoolBranchesId",
                table: "RegistrationAdvertisements",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_SchoolBranches_SchoolBranchesId",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Materials_SchoolBranches_SchoolBranchesId",
                table: "Materials");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationAdvertisements_SchoolBranches_SchoolBranchesId",
                table: "RegistrationAdvertisements");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationAdvertisements_SchoolBranchesId",
                table: "RegistrationAdvertisements");

            migrationBuilder.DropIndex(
                name: "IX_Materials_SchoolBranchesId",
                table: "Materials");

            migrationBuilder.DropIndex(
                name: "IX_Books_SchoolBranchesId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "SchoolBranchesId",
                table: "RegistrationAdvertisements");
        }
    }
}
