using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class APlicstd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MeetingLink",
                table: "Interviews",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StudentApplications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TuitionFeesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolBrancheId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lKPaymentMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentApplications_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_LKPaymentMethods_lKPaymentMethodId",
                        column: x => x.lKPaymentMethodId,
                        principalTable: "LKPaymentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_SchoolBranches_SchoolBrancheId",
                        column: x => x.SchoolBrancheId,
                        principalTable: "SchoolBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_TuitionFees_TuitionFeesId",
                        column: x => x.TuitionFeesId,
                        principalTable: "TuitionFees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentApplicationOffers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TuitionFeesPaidServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfferId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentApplicationOffers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentApplicationOffers_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentApplicationOffers_StudentApplications_StudentApplicationId",
                        column: x => x.StudentApplicationId,
                        principalTable: "StudentApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentApplicationOffers_TuitionFeesPaidServices_TuitionFeesPaidServiceId",
                        column: x => x.TuitionFeesPaidServiceId,
                        principalTable: "TuitionFeesPaidServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentApplicationPaidServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfferId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentApplicationPaidServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentApplicationPaidServices_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplicationPaidServices_StudentApplications_StudentApplicationId",
                        column: x => x.StudentApplicationId,
                        principalTable: "StudentApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_OfferId",
                table: "StudentApplicationOffers",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_StudentApplicationId_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers",
                columns: new[] { "StudentApplicationId", "TuitionFeesPaidServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_TuitionFeesPaidServiceId",
                table: "StudentApplicationOffers",
                column: "TuitionFeesPaidServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationPaidServices_OfferId",
                table: "StudentApplicationPaidServices",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationPaidServices_StudentApplicationId_OfferId",
                table: "StudentApplicationPaidServices",
                columns: new[] { "StudentApplicationId", "OfferId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_GradeId",
                table: "StudentApplications",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_lKPaymentMethodId",
                table: "StudentApplications",
                column: "lKPaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_SchoolBrancheId",
                table: "StudentApplications",
                column: "SchoolBrancheId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_StudentId",
                table: "StudentApplications",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_TuitionFeesId",
                table: "StudentApplications",
                column: "TuitionFeesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentApplicationOffers");

            migrationBuilder.DropTable(
                name: "StudentApplicationPaidServices");

            migrationBuilder.DropTable(
                name: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "MeetingLink",
                table: "Interviews");
        }
    }
}
