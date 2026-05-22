using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibManageDALLibrary.Migrations
{
    /// <inheritdoc />
    public partial class AddBookFieldsAndEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaymentDate",
                table: "FinePayments",
                newName: "CreatedDate");

            migrationBuilder.AddColumn<int>(
                name: "FineType",
                table: "FinePayments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "FinePayments",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidDate",
                table: "FinePayments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaidStatus",
                table: "FinePayments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Books",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ISBN",
                table: "Books",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PublicationYear",
                table: "Books",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "BookCategories",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FineType",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "PaidDate",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "PaidStatus",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "ISBN",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PublicationYear",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "BookCategories");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "FinePayments",
                newName: "PaymentDate");
        }
    }
}
