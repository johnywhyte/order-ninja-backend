using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagementApp.DbService.Migrations
{
    /// <inheritdoc />
    public partial class addtblorderdetailsaddonstable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TblCustomizeOptions_TblOrderDetails_TblOrderDetailsId",
                table: "TblCustomizeOptions");

            migrationBuilder.DropIndex(
                name: "IX_TblCustomizeOptions_TblOrderDetailsId",
                table: "TblCustomizeOptions");

            migrationBuilder.DropColumn(
                name: "TblOrderDetailsId",
                table: "TblCustomizeOptions");

            migrationBuilder.CreateTable(
                name: "TblOrderDetailsAddOns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AddOnName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    TblOrderDetailsId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblOrderDetailsAddOns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TblOrderDetailsAddOns_TblOrderDetails_TblOrderDetailsId",
                        column: x => x.TblOrderDetailsId,
                        principalTable: "TblOrderDetails",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_TblOrderDetailsAddOns_TblOrderDetailsId",
                table: "TblOrderDetailsAddOns",
                column: "TblOrderDetailsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblOrderDetailsAddOns");

            migrationBuilder.AddColumn<Guid>(
                name: "TblOrderDetailsId",
                table: "TblCustomizeOptions",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_TblCustomizeOptions_TblOrderDetailsId",
                table: "TblCustomizeOptions",
                column: "TblOrderDetailsId");

            migrationBuilder.AddForeignKey(
                name: "FK_TblCustomizeOptions_TblOrderDetails_TblOrderDetailsId",
                table: "TblCustomizeOptions",
                column: "TblOrderDetailsId",
                principalTable: "TblOrderDetails",
                principalColumn: "Id");
        }
    }
}
