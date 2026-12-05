# Reglas de negocio

**Responsable:** Albert

Cada regla lanza una `ReglaNegocioException` con su código; la API responde **409 Conflict** con el mensaje en `title` y el código en `detail` (por ejemplo, `"Regla RN-09"`).

| Código | Regla | Dónde se valida | Estado |
| --- | --- | --- | --- |
| RN-01 | Solo puede haber un sprint activo por proyecto | `Sprint.Iniciar()` + índice único parcial `ux_sprints_un_activo_por_proyecto` (traducido a 409 en `UnitOfWork`) | **Implementada** |
| RN-02 | Solo el Product Owner crea, edita, prioriza, reordena y elimina historias y épicas | Casos de uso del backlog + `IAutorizacionProyecto` | **Implementada** |
| RN-03 | Solo el Scrum Master crea, planifica, inicia y cierra sprints | Casos de uso de sprints + `IAutorizacionProyecto` | **Implementada** |
| RN-04 | Los puntos solo admiten 1, 2, 3, 5, 8, 13 o 21 | `Historia.Estimar()` + check `ck_historias_puntos_fibonacci` | **Implementada** |
| RN-05 | Una historia sin puntos no puede entrar a un sprint | `Sprint.AgregarHistoria()` → `Historia.MoverASprint()` | **Implementada** |
| RN-06 | No se cierra un sprint con historias en revisión; las pendientes vuelven al backlog | `Sprint.Cerrar()` | **Implementada** |
| RN-07 | Una historia pasa a Hecho solo desde En revisión y con todos sus criterios cumplidos | `Historia.CambiarEstado()` y `Historia.MarcarCriterio()` | **Implementada** |
| RN-08 | La fecha de fin del sprint es posterior a la de inicio y dura de 1 a 4 semanas (7 a 28 días contando ambos) | `Sprint.Crear()` + check `ck_sprints_fechas` | **Implementada** |
| RN-09 | Un proyecto siempre tiene al menos un Product Owner | `Proyecto.QuitarMiembro()` y `Proyecto.CambiarRolMiembro()` | **Implementada** |
| RN-10 | Las sugerencias de la IA no se guardan como datos hasta que el usuario las acepta | `AsistenteIaService` (solo guarda la sugerencia) + `AceptarSugerencia` + `SugerenciaIa.Aceptar()` | **Implementada** |

## Reglas complementarias

| Código | Regla | Respuesta |
| --- | --- | --- |
| MIEMBRO-DUPLICADO | Un usuario no puede ser miembro dos veces del mismo proyecto | 409 |
| MIEMBRO-NO-EXISTE | No se puede cambiar el rol ni quitar a alguien que no es miembro | 409 |
| — | Estimar lo puede hacer cualquier miembro: el equipo estima, el PO prioriza | — |
| — | Una historia que está en un sprint no se puede eliminar; primero se quita del sprint | 409 |
| — | Al reordenar, la lista debe traer todas las historias del proyecto | 409 |
| — | La épica de una historia debe ser del mismo proyecto | 404 |
| SPRINT-NO-PLANIFICADO | Solo se inicia un sprint en estado Planificado | 409 |
| SPRINT-NO-ACTIVO | Solo se cierra un sprint en estado Activo | 409 |
| SPRINT-CERRADO | Un sprint cerrado no admite ni pierde historias | 409 |
| HISTORIA-EN-OTRO-SPRINT | Una historia no puede estar en dos sprints a la vez | 409 |
| HISTORIA-NO-EN-SPRINT | Solo se quita del sprint una historia que esté en él | 409 |
| HISTORIA-TERMINADA | Una historia en Hecho no se puede quitar del sprint | 409 |
| — | La historia que se mete en un sprint debe ser del mismo proyecto | 404 |
| HISTORIA-SIN-SPRINT | Solo se mueve en el tablero una historia que está en un sprint | 409 |
| SPRINT-NO-ACTIVO | El tablero solo se mueve mientras el sprint está activo | 409 |
| ASIGNADO-NO-MIEMBRO | Una historia solo se asigna a un miembro del proyecto | 409 |
| CRITERIO-NO-EXISTE | El criterio debe pertenecer a la historia | 409 |
| — | En una historia en Hecho no se desmarcan criterios; primero se reabre (RN-07) | 409 |
| — | Una historia en Hecho se puede reabrir moviéndola a otra columna | — |
| — | Una historia sin criterios puede pasar de En revisión a Hecho | — |
| RN-10 | Una sugerencia ya aceptada o rechazada no se puede volver a aceptar | 409 |
| SUGERENCIA-NO-ACEPTABLE | El resumen de sprint y el chat son informativos: no se aceptan | 409 |
| — | Aceptar historias o criterios sugeridos exige Product Owner; aceptar una estimación, ser miembro | 403 |

## Ejemplos

**RN-04.** Eliana estima una historia en 5 puntos y se guarda. Si alguien envía 4, la API responde 409 con el mensaje "4 no es una estimación válida. Usa 1, 2, 3, 5, 8, 13 o 21."

**RN-01 y RN-06.** Eliana (Scrum Master) inicia el Sprint 1. Si intenta iniciar el Sprint 2 antes de cerrar el 1, la API responde 409 RN-01.
- Al cerrar el Sprint 1 con una historia en revisión, la API responde 409 RN-06.
- Cuando esa historia pasa a Hecho, el cierre funciona: lo terminado se queda en el sprint y lo pendiente vuelve al backlog.

**RN-07.** Ezequiel mueve "Login" de Por hacer a Hecho y la API responde 409: primero debe pasar por En revisión.
- Ya en En revisión, si falta un criterio por cumplir, responde 409 "Faltan 1 criterio(s) de aceptación por cumplir."
- Cuando marca todos los criterios, la historia pasa a Hecho. Cada movimiento queda en el historial con quién lo hizo y cuándo.

**RN-10.** Albert pide a la IA historias para "inicio de sesión". La IA propone 3, pero el backlog no cambia.
- Albert edita una, descarta dos y pulsa Aceptar: solo entonces se crea 1 historia.
- Si vuelve a pulsar Aceptar, la API responde 409 "Esta sugerencia ya fue aceptada." y no se duplica nada.

**RN-05.** Si Eliana intenta meter en el sprint una historia sin estimar, la API responde 409 con "La historia no tiene puntos. Estímala antes de agregarla al sprint."

**RN-09.** Albert crea el proyecto y queda como único Product Owner.
- Si intenta salir del proyecto o cambiarse a Desarrollador, la API responde 409.
- Cuando nombra a Eliana como Product Owner, ya puede cambiar su propio rol o salir.
