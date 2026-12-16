using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webBanHang.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAuditFieldsForConfigTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ShippingFees",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "ShippingFees",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ShippingFees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "ShippingFees",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ButtonText",
                table: "PopupSettings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ButtonLink",
                table: "PopupSettings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PopupSettings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "PopupSettings",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "PopupSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "PopupSettings",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SystemEmailPassword",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SystemEmail",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ShopName",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "City",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "BankName",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "BankAccount",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ContactInfos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "ContactInfos",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ContactInfos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "ContactInfos",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Banners",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "Banners",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Banners",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "Banners",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShippingFees_CreatedByUserId",
                table: "ShippingFees",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShippingFees_UpdatedByUserId",
                table: "ShippingFees",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PopupSettings_CreatedByUserId",
                table: "PopupSettings",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PopupSettings_UpdatedByUserId",
                table: "PopupSettings",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactInfos_CreatedByUserId",
                table: "ContactInfos",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactInfos_UpdatedByUserId",
                table: "ContactInfos",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Banners_CreatedByUserId",
                table: "Banners",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Banners_UpdatedByUserId",
                table: "Banners",
                column: "UpdatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Banners_AspNetUsers_CreatedByUserId",
                table: "Banners",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Banners_AspNetUsers_UpdatedByUserId",
                table: "Banners",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactInfos_AspNetUsers_CreatedByUserId",
                table: "ContactInfos",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactInfos_AspNetUsers_UpdatedByUserId",
                table: "ContactInfos",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PopupSettings_AspNetUsers_CreatedByUserId",
                table: "PopupSettings",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PopupSettings_AspNetUsers_UpdatedByUserId",
                table: "PopupSettings",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShippingFees_AspNetUsers_CreatedByUserId",
                table: "ShippingFees",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShippingFees_AspNetUsers_UpdatedByUserId",
                table: "ShippingFees",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Banners_AspNetUsers_CreatedByUserId",
                table: "Banners");

            migrationBuilder.DropForeignKey(
                name: "FK_Banners_AspNetUsers_UpdatedByUserId",
                table: "Banners");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactInfos_AspNetUsers_CreatedByUserId",
                table: "ContactInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactInfos_AspNetUsers_UpdatedByUserId",
                table: "ContactInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_PopupSettings_AspNetUsers_CreatedByUserId",
                table: "PopupSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_PopupSettings_AspNetUsers_UpdatedByUserId",
                table: "PopupSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_ShippingFees_AspNetUsers_CreatedByUserId",
                table: "ShippingFees");

            migrationBuilder.DropForeignKey(
                name: "FK_ShippingFees_AspNetUsers_UpdatedByUserId",
                table: "ShippingFees");

            migrationBuilder.DropIndex(
                name: "IX_ShippingFees_CreatedByUserId",
                table: "ShippingFees");

            migrationBuilder.DropIndex(
                name: "IX_ShippingFees_UpdatedByUserId",
                table: "ShippingFees");

            migrationBuilder.DropIndex(
                name: "IX_PopupSettings_CreatedByUserId",
                table: "PopupSettings");

            migrationBuilder.DropIndex(
                name: "IX_PopupSettings_UpdatedByUserId",
                table: "PopupSettings");

            migrationBuilder.DropIndex(
                name: "IX_ContactInfos_CreatedByUserId",
                table: "ContactInfos");

            migrationBuilder.DropIndex(
                name: "IX_ContactInfos_UpdatedByUserId",
                table: "ContactInfos");

            migrationBuilder.DropIndex(
                name: "IX_Banners_CreatedByUserId",
                table: "Banners");

            migrationBuilder.DropIndex(
                name: "IX_Banners_UpdatedByUserId",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ShippingFees");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ShippingFees");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ShippingFees");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "ShippingFees");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PopupSettings");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "PopupSettings");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "PopupSettings");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "PopupSettings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "ContactInfos");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Banners");

            migrationBuilder.AlterColumn<string>(
                name: "ButtonText",
                table: "PopupSettings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ButtonLink",
                table: "PopupSettings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SystemEmailPassword",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SystemEmail",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ShopName",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "City",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BankName",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BankAccount",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
