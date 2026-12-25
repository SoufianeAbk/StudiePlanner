using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudiePlanner.Data.Migrations;

/// <inheritdoc />
public partial class _20261224150114_EvenementenToevoegen : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Evenementen",
            schema: "studieplanner",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Titel = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Datum = table.Column<DateOnly>(type: "date", nullable: false),
                GebruikerId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Evenementen", x => x.Id);
                table.ForeignKey(
                    name: "FK_Evenementen_AspNetUsers_GebruikerId",
                    column: x => x.GebruikerId,
                    principalSchema: "studieplanner",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Evenementen_GebruikerId",
            schema: "studieplanner",
            table: "Evenementen",
            column: "GebruikerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Evenementen",
            schema: "studieplanner");
    }
}
