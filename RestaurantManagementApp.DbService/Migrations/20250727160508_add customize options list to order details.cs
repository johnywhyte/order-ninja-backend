using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagementApp.DbService.Migrations
{
    /// <inheritdoc />
    public partial class addcustomizeoptionslisttoorderdetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TblOrderDetailsId",
                table: "TblCustomizeOptions",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "TblCarts",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<int>(
                name: "Total",
                table: "TblCarts",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");
        }
    }
}
