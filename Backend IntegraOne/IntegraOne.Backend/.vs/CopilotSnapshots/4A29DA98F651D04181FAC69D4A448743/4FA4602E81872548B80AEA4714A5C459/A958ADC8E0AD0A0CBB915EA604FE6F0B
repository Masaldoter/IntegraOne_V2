using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntegraOne.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSyncMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "company",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalId",
                table: "company",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDirty",
                table: "company",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSyncAt",
                table: "company",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "company",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "branch",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalId",
                table: "branch",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDirty",
                table: "branch",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSyncAt",
                table: "branch",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "branch",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "company");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "company");

            migrationBuilder.DropColumn(
                name: "IsDirty",
                table: "company");

            migrationBuilder.DropColumn(
                name: "LastSyncAt",
                table: "company");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "company");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "branch");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "branch");

            migrationBuilder.DropColumn(
                name: "IsDirty",
                table: "branch");

            migrationBuilder.DropColumn(
                name: "LastSyncAt",
                table: "branch");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "branch");
        }
    }
}
