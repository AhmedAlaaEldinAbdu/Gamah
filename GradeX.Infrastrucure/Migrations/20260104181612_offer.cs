using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class offer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_SchoolBrancheId",
                table: "Offers");

            migrationBuilder.AddColumn<int>(
                name: "ApplyOn",
                table: "Offers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "MatchAllConditions",
                table: "Offers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "OfferConditions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfferId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Field = table.Column<int>(type: "int", nullable: false),
                    Operator = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferConditions_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_SchoolBrancheId_IsActive_StartDate_EndDate",
                table: "Offers",
                columns: new[] { "SchoolBrancheId", "IsActive", "StartDate", "EndDate" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Offer_AmountOrPercentage",
                table: "Offers",
                sql: "([OfferType] = 1 AND [Amount] IS NOT NULL AND [Amount] > 0 AND [Percentage] IS NULL) OR ([OfferType] = 2 AND [Percentage] IS NOT NULL AND [Percentage] > 0 AND [Percentage] <= 100 AND [Amount] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Offer_DateRange",
                table: "Offers",
                sql: "[StartDate] < [EndDate]");

            migrationBuilder.CreateIndex(
                name: "IX_OfferConditions_OfferId_Field",
                table: "OfferConditions",
                columns: new[] { "OfferId", "Field" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OfferConditions");

            migrationBuilder.DropIndex(
                name: "IX_Offers_SchoolBrancheId_IsActive_StartDate_EndDate",
                table: "Offers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Offer_AmountOrPercentage",
                table: "Offers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Offer_DateRange",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "ApplyOn",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "MatchAllConditions",
                table: "Offers");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_SchoolBrancheId",
                table: "Offers",
                column: "SchoolBrancheId");
        }
    }
}
