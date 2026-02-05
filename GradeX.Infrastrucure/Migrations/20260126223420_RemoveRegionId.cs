using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRegionId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LKUniversities_Regions_RegionId",
                table: "LKUniversities");

            migrationBuilder.DropIndex(
                name: "IX_LKUniversities_RegionId",
                table: "LKUniversities");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "LKUniversities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RegionId",
                table: "LKUniversities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LKUniversities_RegionId",
                table: "LKUniversities",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_LKUniversities_Regions_RegionId",
                table: "LKUniversities",
                column: "RegionId",
                principalTable: "Regions",
                principalColumn: "Id");
        }
    }
}
