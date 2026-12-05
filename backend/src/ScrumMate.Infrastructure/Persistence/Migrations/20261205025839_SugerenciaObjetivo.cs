using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScrumMate.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class SugerenciaObjetivo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_sugerencias_ia_proyecto_id",
            table: "sugerencias_ia");

        migrationBuilder.AddColumn<Guid>(
            name: "objetivo_id",
            table: "sugerencias_ia",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_sugerencias_ia_proyecto_id_tipo",
            table: "sugerencias_ia",
            columns: new[] { "proyecto_id", "tipo" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_sugerencias_ia_proyecto_id_tipo",
            table: "sugerencias_ia");

        migrationBuilder.DropColumn(
            name: "objetivo_id",
            table: "sugerencias_ia");

        migrationBuilder.CreateIndex(
            name: "ix_sugerencias_ia_proyecto_id",
            table: "sugerencias_ia",
            column: "proyecto_id");
    }
}
