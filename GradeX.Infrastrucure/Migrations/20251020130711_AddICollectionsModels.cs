using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddICollectionsModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LicensesAttachments_Schools_SchoolId",
                table: "LicensesAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_Schools_LKApplicationFeatures_LKApplicationFeaturesId",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_Schools_LKApplicationFeaturesId",
                table: "Schools");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LicensesAttachments",
                table: "LicensesAttachments");

            migrationBuilder.DropColumn(
                name: "LKApplicationFeaturesId",
                table: "Schools");

            migrationBuilder.RenameTable(
                name: "LicensesAttachments",
                newName: "LicensesAttachmentsSchool");

            migrationBuilder.RenameIndex(
                name: "IX_LicensesAttachments_SchoolId",
                table: "LicensesAttachmentsSchool",
                newName: "IX_LicensesAttachmentsSchool_SchoolId");

            migrationBuilder.RenameIndex(
                name: "IX_LicensesAttachments_FileName",
                table: "LicensesAttachmentsSchool",
                newName: "IX_LicensesAttachmentsSchool_FileName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LicensesAttachmentsSchool",
                table: "LicensesAttachmentsSchool",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "LicensesAttachmentsFacilities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AttachmentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LKFacilitieId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicensesAttachmentsFacilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicensesAttachmentsFacilities_LKFacilities_LKFacilitieId",
                        column: x => x.LKFacilitieId,
                        principalTable: "LKFacilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SchoolApplicationFeatures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKApplicationFeatureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKApplicationFeaturesId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolApplicationFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolApplicationFeatures_LKApplicationFeatures_LKApplicationFeatureId",
                        column: x => x.LKApplicationFeatureId,
                        principalTable: "LKApplicationFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolApplicationFeatures_LKApplicationFeatures_LKApplicationFeaturesId",
                        column: x => x.LKApplicationFeaturesId,
                        principalTable: "LKApplicationFeatures",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SchoolApplicationFeatures_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LicensesAttachmentsFacilities_FileName",
                table: "LicensesAttachmentsFacilities",
                column: "FileName");

            migrationBuilder.CreateIndex(
                name: "IX_LicensesAttachmentsFacilities_LKFacilitieId",
                table: "LicensesAttachmentsFacilities",
                column: "LKFacilitieId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolApplicationFeatures_LKApplicationFeatureId",
                table: "SchoolApplicationFeatures",
                column: "LKApplicationFeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolApplicationFeatures_LKApplicationFeaturesId",
                table: "SchoolApplicationFeatures",
                column: "LKApplicationFeaturesId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolApplicationFeatures_SchoolId",
                table: "SchoolApplicationFeatures",
                column: "SchoolId");

            migrationBuilder.AddForeignKey(
                name: "FK_LicensesAttachmentsSchool_Schools_SchoolId",
                table: "LicensesAttachmentsSchool",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LicensesAttachmentsSchool_Schools_SchoolId",
                table: "LicensesAttachmentsSchool");

            migrationBuilder.DropTable(
                name: "LicensesAttachmentsFacilities");

            migrationBuilder.DropTable(
                name: "SchoolApplicationFeatures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LicensesAttachmentsSchool",
                table: "LicensesAttachmentsSchool");

            migrationBuilder.RenameTable(
                name: "LicensesAttachmentsSchool",
                newName: "LicensesAttachments");

            migrationBuilder.RenameIndex(
                name: "IX_LicensesAttachmentsSchool_SchoolId",
                table: "LicensesAttachments",
                newName: "IX_LicensesAttachments_SchoolId");

            migrationBuilder.RenameIndex(
                name: "IX_LicensesAttachmentsSchool_FileName",
                table: "LicensesAttachments",
                newName: "IX_LicensesAttachments_FileName");

            migrationBuilder.AddColumn<Guid>(
                name: "LKApplicationFeaturesId",
                table: "Schools",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_LicensesAttachments",
                table: "LicensesAttachments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_LKApplicationFeaturesId",
                table: "Schools",
                column: "LKApplicationFeaturesId");

            migrationBuilder.AddForeignKey(
                name: "FK_LicensesAttachments_Schools_SchoolId",
                table: "LicensesAttachments",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_LKApplicationFeatures_LKApplicationFeaturesId",
                table: "Schools",
                column: "LKApplicationFeaturesId",
                principalTable: "LKApplicationFeatures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
