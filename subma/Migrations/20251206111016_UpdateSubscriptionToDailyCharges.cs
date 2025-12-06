using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace subma.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSubscriptionToDailyCharges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "End",
                table: "Subscriptions");

            migrationBuilder.AddColumn<DateTime>(
                name: "PausedAt",
                table: "Subscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResumedAt",
                table: "Subscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DaysCount",
                table: "InvoiceItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerDay",
                table: "InvoiceItems",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "DailyCharges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChargeDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SubscriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApplicationId1 = table.Column<Guid>(type: "uuid", nullable: true),
                    InvoiceId1 = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyCharges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyCharges_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyCharges_Applications_ApplicationId1",
                        column: x => x.ApplicationId1,
                        principalTable: "Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyCharges_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_DailyCharges_Invoices_InvoiceId1",
                        column: x => x.InvoiceId1,
                        principalTable: "Invoices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyCharges_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyCharges_ApplicationId",
                table: "DailyCharges",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyCharges_ApplicationId1",
                table: "DailyCharges",
                column: "ApplicationId1");

            migrationBuilder.CreateIndex(
                name: "IX_DailyCharges_ChargeDate",
                table: "DailyCharges",
                column: "ChargeDate");

            migrationBuilder.CreateIndex(
                name: "IX_DailyCharges_InvoiceId",
                table: "DailyCharges",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyCharges_InvoiceId1",
                table: "DailyCharges",
                column: "InvoiceId1");

            migrationBuilder.CreateIndex(
                name: "IX_DailyCharges_SubscriptionId_ChargeDate",
                table: "DailyCharges",
                columns: new[] { "SubscriptionId", "ChargeDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyCharges");

            migrationBuilder.DropColumn(
                name: "PausedAt",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "ResumedAt",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "DaysCount",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "PricePerDay",
                table: "InvoiceItems");

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                table: "Subscriptions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
