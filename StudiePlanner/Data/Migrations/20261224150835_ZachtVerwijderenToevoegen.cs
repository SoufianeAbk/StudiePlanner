using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudiePlanner.Data.Migrations;

/// <inheritdoc />
public partial class _20261224150835_ZachtVerwijderenToevoegen : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Vakken",
            type: "timestamp without time zone",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Studiesessies",
            type: "timestamp without time zone",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Opdrachten",
            type: "timestamp without time zone",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Evenementen",
            type: "timestamp without time zone",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Vakken");

        migrationBuilder.DropColumn(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Studiesessies");

        migrationBuilder.DropColumn(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Opdrachten");

        migrationBuilder.DropColumn(
            name: "VerwijderdOp",
            schema: "studieplanner",
            table: "Evenementen");
    }
}
