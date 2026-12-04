using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScrumMate.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class SprintPuntosAlCierre : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "puntos_comprometidos_al_cierre",
            table: "sprints",
            type: "integer",
            nullable: true);

        migrationBuilder.AddCheckConstraint(
            name: "ck_sprints_puntos_al_cierre",
            table: "sprints",
            sql: "puntos_comprometidos_al_cierre IS NULL OR puntos_comprometidos_al_cierre >= 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "ck_sprints_puntos_al_cierre",
            table: "sprints");

        migrationBuilder.DropColumn(
            name: "puntos_comprometidos_al_cierre",
            table: "sprints");
    }
}
