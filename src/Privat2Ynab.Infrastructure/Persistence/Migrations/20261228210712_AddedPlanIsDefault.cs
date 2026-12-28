using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Privat2Ynab.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261228210712_AddedPlanIsDefault : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsDefault",
            table: "Plans",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateIndex(
            name: "IX_Plans_IsDefault",
            table: "Plans",
            column: "IsDefault",
            unique: true,
            filter: "IsDefault = 1");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Plans_IsDefault",
            table: "Plans");

        migrationBuilder.DropColumn(
            name: "IsDefault",
            table: "Plans");
    }
}
