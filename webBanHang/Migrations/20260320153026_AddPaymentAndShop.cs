using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webBanHang.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentAndShop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankAccount",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShopName",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAccount",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "City",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "ShopName",
                table: "ContactInfos");
        }
    }
}
