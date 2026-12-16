using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webBanHang.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAuditFieldsForNewsAndAbout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "NewsSections",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "NewsSections",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "NewsSections",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "NewsSections",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "NewsPosts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "NewsPosts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AboutPages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "AboutPages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "AboutPages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "AboutPages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AboutPageImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "AboutPageImages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "AboutPageImages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "AboutPageImages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsSections_CreatedByUserId",
                table: "NewsSections",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_NewsSections_UpdatedByUserId",
                table: "NewsSections",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_NewsPosts_CreatedByUserId",
                table: "NewsPosts",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_NewsPosts_UpdatedByUserId",
                table: "NewsPosts",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutPages_CreatedByUserId",
                table: "AboutPages",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutPages_UpdatedByUserId",
                table: "AboutPages",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutPageImages_CreatedByUserId",
                table: "AboutPageImages",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutPageImages_UpdatedByUserId",
                table: "AboutPageImages",
                column: "UpdatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AboutPageImages_AspNetUsers_CreatedByUserId",
                table: "AboutPageImages",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AboutPageImages_AspNetUsers_UpdatedByUserId",
                table: "AboutPageImages",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AboutPages_AspNetUsers_CreatedByUserId",
                table: "AboutPages",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AboutPages_AspNetUsers_UpdatedByUserId",
                table: "AboutPages",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsPosts_AspNetUsers_CreatedByUserId",
                table: "NewsPosts",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsPosts_AspNetUsers_UpdatedByUserId",
                table: "NewsPosts",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsSections_AspNetUsers_CreatedByUserId",
                table: "NewsSections",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NewsSections_AspNetUsers_UpdatedByUserId",
                table: "NewsSections",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AboutPageImages_AspNetUsers_CreatedByUserId",
                table: "AboutPageImages");

            migrationBuilder.DropForeignKey(
                name: "FK_AboutPageImages_AspNetUsers_UpdatedByUserId",
                table: "AboutPageImages");

            migrationBuilder.DropForeignKey(
                name: "FK_AboutPages_AspNetUsers_CreatedByUserId",
                table: "AboutPages");

            migrationBuilder.DropForeignKey(
                name: "FK_AboutPages_AspNetUsers_UpdatedByUserId",
                table: "AboutPages");

            migrationBuilder.DropForeignKey(
                name: "FK_NewsPosts_AspNetUsers_CreatedByUserId",
                table: "NewsPosts");

            migrationBuilder.DropForeignKey(
                name: "FK_NewsPosts_AspNetUsers_UpdatedByUserId",
                table: "NewsPosts");

            migrationBuilder.DropForeignKey(
                name: "FK_NewsSections_AspNetUsers_CreatedByUserId",
                table: "NewsSections");

            migrationBuilder.DropForeignKey(
                name: "FK_NewsSections_AspNetUsers_UpdatedByUserId",
                table: "NewsSections");

            migrationBuilder.DropIndex(
                name: "IX_NewsSections_CreatedByUserId",
                table: "NewsSections");

            migrationBuilder.DropIndex(
                name: "IX_NewsSections_UpdatedByUserId",
                table: "NewsSections");

            migrationBuilder.DropIndex(
                name: "IX_NewsPosts_CreatedByUserId",
                table: "NewsPosts");

            migrationBuilder.DropIndex(
                name: "IX_NewsPosts_UpdatedByUserId",
                table: "NewsPosts");

            migrationBuilder.DropIndex(
                name: "IX_AboutPages_CreatedByUserId",
                table: "AboutPages");

            migrationBuilder.DropIndex(
                name: "IX_AboutPages_UpdatedByUserId",
                table: "AboutPages");

            migrationBuilder.DropIndex(
                name: "IX_AboutPageImages_CreatedByUserId",
                table: "AboutPageImages");

            migrationBuilder.DropIndex(
                name: "IX_AboutPageImages_UpdatedByUserId",
                table: "AboutPageImages");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "NewsSections");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "NewsSections");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "NewsSections");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "NewsSections");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "NewsPosts");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "NewsPosts");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AboutPages");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "AboutPages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "AboutPages");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "AboutPages");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AboutPageImages");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "AboutPageImages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "AboutPageImages");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "AboutPageImages");
        }
    }
}
