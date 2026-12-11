using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Infrastructure.Persistence;

/// <summary>
/// Datos de demostración: tres usuarios (PO, SM y Dev), el proyecto "ScrumMate (demo)" con épicas,
/// historias con criterios, un sprint cerrado (velocidad), uno activo (tablero y burndown) y uno planificado.
/// Solo se ejecuta si está activado <c>Demo:Sembrar</c> y no existe todavía el usuario demo.
/// </summary>
public sealed class DbSeeder
{
    public const string SeccionConfiguracion = "Demo:Sembrar";
    public const string EmailProductOwner = "po@demo.scrummate.local";
    public const string EmailScrumMaster = "sm@demo.scrummate.local";
    public const string EmailDesarrollador = "dev@demo.scrummate.local";

    /// <summary>Contraseña de los tres usuarios demo. Solo para desarrollo y la demo local.</summary>
    public const string PasswordDemo = "Demo1234";

    public const string NombreProyecto = "ScrumMate (demo)";

    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly TimeProvider _reloj;
    private readonly List<(HistorialEstado Cambio, DateTime Fecha)> _fechas = new();

    public DbSeeder(AppDbContext db, IPasswordHasher hasher, TimeProvider reloj)
    {
        _db = db;
        _hasher = hasher;
        _reloj = reloj;
    }

    /// <summary>Crea los datos demo. Devuelve false si ya existían (es idempotente).</summary>
    public async Task<bool> SembrarAsync(CancellationToken ct = default)
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email == EmailProductOwner, ct))
        {
            return false;
        }

        _fechas.Clear();
        var hash = _hasher.Hash(PasswordDemo);
        var po = Usuario.Crear("Ana Pérez (PO)", EmailProductOwner, hash);
        var sm = Usuario.Crear("Bruno Díaz (SM)", EmailScrumMaster, hash);
        var dev = Usuario.Crear("Carla Gómez (Dev)", EmailDesarrollador, hash);

        var proyecto = Proyecto.Crear(NombreProyecto,
            "Proyecto de ejemplo para recorrer el backlog, el tablero, los reportes y el asistente de IA.", po.Id);
        proyecto.AgregarMiembro(sm.Id, RolProyecto.ScrumMaster);
        proyecto.AgregarMiembro(dev.Id, RolProyecto.Desarrollador);

        var auth = Epica.Crear(proyecto.Id, "Autenticación y equipo", "Registro, sesión y miembros del proyecto.", "#2563eb");
        var tablero = Epica.Crear(proyecto.Id, "Tablero y reportes", "Kanban, burndown y velocidad.", "#16a34a");
        var ia = Epica.Crear(proyecto.Id, "Asistente de IA", "Sugerencias con Ollama revisadas por el equipo.", "#9333ea");

        var orden = 0;
        Historia Nueva(string titulo, string descripcion, Prioridad prioridad, Epica epica, int? puntos, params (string Dado, string Cuando, string Entonces)[] criterios)
        {
            var historia = Historia.Crear(proyecto.Id, titulo, descripcion, prioridad, epica.Id, ++orden);
            foreach (var (dado, cuando, entonces) in criterios)
            {
                historia.AgregarCriterio(dado, cuando, entonces);
            }

            if (puntos is not null)
            {
                historia.Estimar(puntos.Value);
            }

            historia.AsignarA(dev.Id);
            return historia;
        }

        var registro = Nueva("Registro de usuarios", "Como visitante quiero crear una cuenta para usar ScrumMate.", Prioridad.Alta, auth, 3,
            ("un correo que no existe", "envío el formulario de registro", "se crea mi cuenta"),
            ("un correo ya registrado", "intento registrarme", "veo un aviso de correo repetido"));
        var login = Nueva("Inicio de sesión con JWT", "Como usuario quiero iniciar sesión para ver mis proyectos.", Prioridad.Alta, auth, 5,
            ("credenciales válidas", "pulso Entrar", "veo mis proyectos"));
        var miembros = Nueva("Crear proyecto y agregar miembros", "Como PO quiero invitar a mi equipo con un rol.", Prioridad.Alta, auth, 8,
            ("soy Product Owner", "agrego un correo con rol Desarrollador", "esa persona ve el proyecto"),
            ("soy el único Product Owner", "intento quitarme", "el sistema lo impide (RN-09)"));
        var recuperar = Nueva("Recuperar contraseña por correo", "Como usuario quiero restablecer mi contraseña si la olvido.", Prioridad.Media, auth, 3,
            ("olvidé mi contraseña", "pido el enlace", "recibo un correo para cambiarla"));

        var kanban = Nueva("Tablero Kanban con 4 columnas", "Como equipo queremos ver el sprint por estado.", Prioridad.Alta, tablero, 8,
            ("un sprint activo", "abro el tablero", "veo Por hacer, En progreso, En revisión y Hecho"));
        var burndown = Nueva("Burndown del sprint", "Como Scrum Master quiero ver los puntos restantes por día.", Prioridad.Media, tablero, 5,
            ("un sprint activo", "abro el burndown", "veo la línea ideal y la real"));
        var generar = Nueva("Generar historias con IA", "Como PO quiero que la IA proponga historias a partir de una idea.", Prioridad.Media, ia, 5,
            ("una idea de al menos 10 caracteres", "pido sugerencias", "veo historias que puedo aceptar o descartar"));
        var estimar = Nueva("Estimar historias con IA", "Como equipo queremos una estimación sugerida en Fibonacci.", Prioridad.Baja, ia, 3,
            ("una historia sin puntos", "pido una estimación", "la IA sugiere puntos con su justificación"));
        var velocidad = Nueva("Exportar reporte de velocidad", "Como Scrum Master quiero descargar la velocidad en CSV.", Prioridad.Baja, tablero, 2,
            ("varios sprints cerrados", "pulso Exportar", "descargo un CSV con comprometidos y completados"));
        var bloqueadas = Nueva("Avisar de historias bloqueadas", "Como Scrum Master quiero saber qué historias llevan días sin moverse.", Prioridad.Media, tablero, null);
        var oscuro = Nueva("Modo oscuro", "Como usuario quiero cambiar el tema de la aplicación.", Prioridad.Baja, auth, null);

        var hoy = DateOnly.FromDateTime(_reloj.GetUtcNow().UtcDateTime);

        // Sprint 1: cerrado. 19 puntos comprometidos, 16 completados; "Recuperar contraseña" vuelve al backlog.
        var sprint1 = Sprint.Crear(proyecto.Id, "Sprint 1", "Que un usuario pueda registrarse, entrar y armar su equipo.", hoy.AddDays(-28), hoy.AddDays(-15));
        foreach (var h in new[] { registro, login, miembros, recuperar })
        {
            sprint1.AgregarHistoria(h);
        }

        sprint1.Iniciar(existeOtroSprintActivo: false);
        Terminar(registro, sprint1.FechaInicio, 1, 3, 4, dev.Id);
        Terminar(login, sprint1.FechaInicio, 2, 6, 8, dev.Id);
        Terminar(miembros, sprint1.FechaInicio, 4, 10, 12, dev.Id);
        Mover(recuperar, EstadoHistoria.EnProgreso, sprint1.FechaInicio.AddDays(11), dev.Id);
        sprint1.Cerrar();

        // Sprint 2: activo, con una historia en cada columna para el tablero y el burndown.
        var sprint2 = Sprint.Crear(proyecto.Id, "Sprint 2", "Tablero y primeras funciones de IA.", hoy.AddDays(-4), hoy.AddDays(9));
        foreach (var h in new[] { kanban, burndown, generar, estimar })
        {
            sprint2.AgregarHistoria(h);
        }

        sprint2.Iniciar(existeOtroSprintActivo: false);
        Terminar(kanban, sprint2.FechaInicio, 0, 1, 2, dev.Id);
        Mover(burndown, EstadoHistoria.EnProgreso, sprint2.FechaInicio.AddDays(2), dev.Id);
        Mover(burndown, EstadoHistoria.EnRevision, sprint2.FechaInicio.AddDays(3), dev.Id);
        Mover(generar, EstadoHistoria.EnProgreso, sprint2.FechaInicio.AddDays(3), dev.Id);

        // Sprint 3: planificado.
        var sprint3 = Sprint.Crear(proyecto.Id, "Sprint 3", "Reportes exportables.", hoy.AddDays(10), hoy.AddDays(23));
        sprint3.AgregarHistoria(velocidad);

        _db.Usuarios.AddRange(po, sm, dev);
        _db.Proyectos.Add(proyecto);
        _db.Epicas.AddRange(auth, tablero, ia);
        _db.Historias.AddRange(registro, login, miembros, recuperar, kanban, burndown, generar, estimar, velocidad, bloqueadas, oscuro);
        _db.Sprints.AddRange(sprint1, sprint2, sprint3);

        // Fechas reales del historial para que el burndown y el historial se vean como un sprint de verdad.
        foreach (var (cambio, fecha) in _fechas)
        {
            _db.Entry(cambio).Property(c => c.Fecha).CurrentValue = fecha;
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>PorHacer → EnProgreso → EnRevision → Hecho, cumpliendo antes los criterios (RN-07).</summary>
    private void Terminar(Historia historia, DateOnly inicio, int diaProgreso, int diaRevision, int diaHecho, Guid usuario)
    {
        Mover(historia, EstadoHistoria.EnProgreso, inicio.AddDays(diaProgreso), usuario);
        Mover(historia, EstadoHistoria.EnRevision, inicio.AddDays(diaRevision), usuario);
        foreach (var criterio in historia.Criterios)
        {
            historia.MarcarCriterio(criterio.Id, true);
        }

        Mover(historia, EstadoHistoria.Hecho, inicio.AddDays(diaHecho), usuario);
    }

    private void Mover(Historia historia, EstadoHistoria estado, DateOnly dia, Guid usuario)
    {
        historia.CambiarEstado(estado, usuario);
        _fechas.Add((historia.Historial.Last(), dia.ToDateTime(new TimeOnly(15, 0), DateTimeKind.Utc)));
    }
}
