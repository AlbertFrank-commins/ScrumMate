using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScrumMate.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "usuarios",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_usuarios", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "proyectos",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                descripcion = table.Column<string>(type: "text", nullable: true),
                propietario_id = table.Column<Guid>(type: "uuid", nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_proyectos", x => x.id);
                table.ForeignKey(
                    name: "fk_proyectos_usuarios_propietario_id",
                    column: x => x.propietario_id,
                    principalTable: "usuarios",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "epicas",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                proyecto_id = table.Column<Guid>(type: "uuid", nullable: false),
                titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                descripcion = table.Column<string>(type: "text", nullable: true),
                color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_epicas", x => x.id);
                table.ForeignKey(
                    name: "fk_epicas_proyectos_proyecto_id",
                    column: x => x.proyecto_id,
                    principalTable: "proyectos",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "miembros_proyecto",
            columns: table => new
            {
                proyecto_id = table.Column<Guid>(type: "uuid", nullable: false),
                usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                rol = table.Column<short>(type: "smallint", nullable: false),
                unido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_miembros_proyecto", x => new { x.proyecto_id, x.usuario_id });
                table.ForeignKey(
                    name: "fk_miembros_proyecto_proyectos_proyecto_id",
                    column: x => x.proyecto_id,
                    principalTable: "proyectos",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_miembros_proyecto_usuarios_usuario_id",
                    column: x => x.usuario_id,
                    principalTable: "usuarios",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "sprints",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                proyecto_id = table.Column<Guid>(type: "uuid", nullable: false),
                nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                meta = table.Column<string>(type: "text", nullable: true),
                fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                fecha_fin = table.Column<DateOnly>(type: "date", nullable: false),
                estado = table.Column<short>(type: "smallint", nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sprints", x => x.id);
                table.CheckConstraint("ck_sprints_fechas", "fecha_fin > fecha_inicio");
                table.ForeignKey(
                    name: "fk_sprints_proyectos_proyecto_id",
                    column: x => x.proyecto_id,
                    principalTable: "proyectos",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "sugerencias_ia",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                proyecto_id = table.Column<Guid>(type: "uuid", nullable: false),
                usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                tipo = table.Column<short>(type: "smallint", nullable: false),
                entrada = table.Column<string>(type: "text", nullable: false),
                salida_json = table.Column<string>(type: "jsonb", nullable: false),
                aceptada = table.Column<bool>(type: "boolean", nullable: true),
                modelo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                duracion_ms = table.Column<int>(type: "integer", nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sugerencias_ia", x => x.id);
                table.ForeignKey(
                    name: "fk_sugerencias_ia_proyectos_proyecto_id",
                    column: x => x.proyecto_id,
                    principalTable: "proyectos",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_sugerencias_ia_usuarios_usuario_id",
                    column: x => x.usuario_id,
                    principalTable: "usuarios",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "historias",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                proyecto_id = table.Column<Guid>(type: "uuid", nullable: false),
                epica_id = table.Column<Guid>(type: "uuid", nullable: true),
                sprint_id = table.Column<Guid>(type: "uuid", nullable: true),
                titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                descripcion = table.Column<string>(type: "text", nullable: true),
                prioridad = table.Column<short>(type: "smallint", nullable: false),
                puntos = table.Column<short>(type: "smallint", nullable: true),
                estado = table.Column<short>(type: "smallint", nullable: false),
                orden_backlog = table.Column<int>(type: "integer", nullable: false),
                asignado_a_id = table.Column<Guid>(type: "uuid", nullable: true),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_historias", x => x.id);
                table.CheckConstraint("ck_historias_puntos_fibonacci", "puntos IS NULL OR puntos IN (1, 2, 3, 5, 8, 13, 21)");
                table.ForeignKey(
                    name: "fk_historias_epicas_epica_id",
                    column: x => x.epica_id,
                    principalTable: "epicas",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "fk_historias_proyectos_proyecto_id",
                    column: x => x.proyecto_id,
                    principalTable: "proyectos",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_historias_sprints_sprint_id",
                    column: x => x.sprint_id,
                    principalTable: "sprints",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "fk_historias_usuarios_asignado_a_id",
                    column: x => x.asignado_a_id,
                    principalTable: "usuarios",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "criterios_aceptacion",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                historia_id = table.Column<Guid>(type: "uuid", nullable: false),
                dado = table.Column<string>(type: "text", nullable: false),
                cuando = table.Column<string>(type: "text", nullable: false),
                entonces = table.Column<string>(type: "text", nullable: false),
                cumplido = table.Column<bool>(type: "boolean", nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_criterios_aceptacion", x => x.id);
                table.ForeignKey(
                    name: "fk_criterios_aceptacion_historias_historia_id",
                    column: x => x.historia_id,
                    principalTable: "historias",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "historial_estados",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                historia_id = table.Column<Guid>(type: "uuid", nullable: false),
                estado_anterior = table.Column<short>(type: "smallint", nullable: false),
                estado_nuevo = table.Column<short>(type: "smallint", nullable: false),
                usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_historial_estados", x => x.id);
                table.ForeignKey(
                    name: "fk_historial_estados_historias_historia_id",
                    column: x => x.historia_id,
                    principalTable: "historias",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_historial_estados_usuarios_usuario_id",
                    column: x => x.usuario_id,
                    principalTable: "usuarios",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_criterios_aceptacion_historia_id",
            table: "criterios_aceptacion",
            column: "historia_id");

        migrationBuilder.CreateIndex(
            name: "ix_epicas_proyecto_id",
            table: "epicas",
            column: "proyecto_id");

        migrationBuilder.CreateIndex(
            name: "ix_historial_estados_historia_id_fecha",
            table: "historial_estados",
            columns: new[] { "historia_id", "fecha" });

        migrationBuilder.CreateIndex(
            name: "ix_historial_estados_usuario_id",
            table: "historial_estados",
            column: "usuario_id");

        migrationBuilder.CreateIndex(
            name: "ix_historias_asignado_a_id",
            table: "historias",
            column: "asignado_a_id");

        migrationBuilder.CreateIndex(
            name: "ix_historias_epica_id",
            table: "historias",
            column: "epica_id");

        migrationBuilder.CreateIndex(
            name: "ix_historias_proyecto_id_orden_backlog",
            table: "historias",
            columns: new[] { "proyecto_id", "orden_backlog" });

        migrationBuilder.CreateIndex(
            name: "ix_historias_sprint_id",
            table: "historias",
            column: "sprint_id");

        migrationBuilder.CreateIndex(
            name: "ix_miembros_proyecto_usuario_id",
            table: "miembros_proyecto",
            column: "usuario_id");

        migrationBuilder.CreateIndex(
            name: "ix_proyectos_propietario_id",
            table: "proyectos",
            column: "propietario_id");

        migrationBuilder.CreateIndex(
            name: "ux_sprints_un_activo_por_proyecto",
            table: "sprints",
            column: "proyecto_id",
            unique: true,
            filter: "estado = 1");

        migrationBuilder.CreateIndex(
            name: "ix_sugerencias_ia_proyecto_id",
            table: "sugerencias_ia",
            column: "proyecto_id");

        migrationBuilder.CreateIndex(
            name: "ix_sugerencias_ia_usuario_id",
            table: "sugerencias_ia",
            column: "usuario_id");

        migrationBuilder.CreateIndex(
            name: "ix_usuarios_email",
            table: "usuarios",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "criterios_aceptacion");

        migrationBuilder.DropTable(
            name: "historial_estados");

        migrationBuilder.DropTable(
            name: "miembros_proyecto");

        migrationBuilder.DropTable(
            name: "sugerencias_ia");

        migrationBuilder.DropTable(
            name: "historias");

        migrationBuilder.DropTable(
            name: "epicas");

        migrationBuilder.DropTable(
            name: "sprints");

        migrationBuilder.DropTable(
            name: "proyectos");

        migrationBuilder.DropTable(
            name: "usuarios");
    }
}
