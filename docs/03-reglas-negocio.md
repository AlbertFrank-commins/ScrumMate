# Reglas de negocio

**Responsable:** Albert

Cada regla lanza una `ReglaNegocioException` con su código; la API responde **409 Conflict** con el mensaje en `title` y el código en `detail` (por ejemplo, `"Regla RN-09"`).

| Código | Regla | Dónde se valida | Estado |
| --- | --- | --- | --- |
| RN-01 | Solo puede haber un sprint activo por proyecto | `Sprint.Iniciar()` + índice único parcial `ux_sprints_un_activo_por_proyecto` | Índice en BD listo · lógica pendiente (commit 7) |
| RN-02 | Solo el Product Owner crea, prioriza y reordena historias del backlog | Casos de uso del backlog + `IAutorizacionProyecto` | Pendiente (commit 6) |
| RN-03 | Solo el Scrum Master inicia y cierra sprints | Casos de uso de sprints + `IAutorizacionProyecto` | Pendiente (commit 7) |
| RN-04 | Los puntos solo admiten 1, 2, 3, 5, 8, 13 o 21 | `Historia.Estimar()` + check `ck_historias_puntos_fibonacci` | Check en BD listo · lógica pendiente (commit 6) |
| RN-05 | Una historia sin puntos no puede entrar a un sprint | `Sprint.AgregarHistoria()` | Pendiente (commit 7) |
| RN-06 | No se cierra un sprint con historias en revisión; las pendientes vuelven al backlog | `Sprint.Cerrar()` | Pendiente (commit 7) |
| RN-07 | Una historia pasa a Hecho solo desde En revisión y con todos sus criterios cumplidos | `Historia.CambiarEstado()` | Pendiente (commit 8) |
| RN-08 | La fecha de fin del sprint es posterior a la de inicio y dura de 1 a 4 semanas | Validador + `Sprint.Crear()` + check `ck_sprints_fechas` | Check en BD listo · lógica pendiente (commit 7) |
| RN-09 | Un proyecto siempre tiene al menos un Product Owner | `Proyecto.QuitarMiembro()` y `Proyecto.CambiarRolMiembro()` | **Implementada** |
| RN-10 | Las sugerencias de la IA no se guardan como datos hasta que el usuario las acepta | Caso de uso `AceptarSugerencia` | Pendiente (commit 11) |

## Reglas complementarias

| Código | Regla | Respuesta |
| --- | --- | --- |
| MIEMBRO-DUPLICADO | Un usuario no puede ser miembro dos veces del mismo proyecto | 409 |
| MIEMBRO-NO-EXISTE | No se puede cambiar el rol ni quitar a alguien que no es miembro | 409 |

## Ejemplos

**RN-09.** Albert crea el proyecto y queda como único Product Owner.
- Si intenta salir del proyecto o cambiarse a Desarrollador, la API responde 409.
- Cuando nombra a Eliana como Product Owner, ya puede cambiar su propio rol o salir.
