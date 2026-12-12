# RFC-A-16: Correcciones de la IA encontradas en la prueba manual (A-01 y A-02)

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A (B ve el resultado en la pantalla de estimación y en el chat)
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-12
- **Commits:** `fix(ia): estimación sin justificación y avance del sprint en el chat` (el hash queda en el PR)

## Problema

La prueba manual del Módulo B con los usuarios demo (`docs/12-log-pruebas.md`, sección 2.1) encontró dos problemas del asistente:

| ID | Severidad | Qué pasaba | Causa |
| --- | --- | --- | --- |
| A-01 | Alta | `POST /historias/{id}/ia/estimacion` respondía 502 en todas las historias: `qwen2.5:3b` devolvía `justificacion` vacía en los 2 intentos | La plantilla `estimar.v1.md` le mostraba al modelo el ejemplo `{ "puntos": 0, "justificacion": "" }`, y el modelo copiaba la cadena vacía. El validador exige textos no vacíos, así que fallaba dos veces y respondía 502 |
| A-02 | Observación | En el chat, el modelo dijo "80 % de los puntos (13/21)" cuando el avance real era 62 % | El contexto daba los puntos comprometidos y terminados, pero el modelo tenía que hacer la división y la hacía mal |

## Propuesta

| Cambio | Archivo | Efecto |
| --- | --- | --- |
| Plantilla nueva `estimar.v2.md` | `prompts/estimar.v2.md` | Pide la justificación de forma explícita ("Nunca la dejes vacía") y el ejemplo ya no trae una cadena vacía para copiar. `estimar.v1.md` se conserva, como dicta la política de versiones de `prompts/README.md` |
| El servicio usa la v2 | `AsistenteIaService.SugerirEstimacionAsync` | — |
| Justificación opcional al validar | `RespuestaEstimacion(int Puntos, string? Justificacion)` | Si el modelo sugiere puntos válidos sin explicar, no se reintenta ni se responde 502 |
| Texto por defecto | `RespuestasIa.Normalizar` | Una justificación vacía se reemplaza por "El modelo no dio una justificación; revisa la estimación con el equipo." Los puntos siguen pasando por RN-04 |
| Avance calculado en el chat | `AsistenteIaService.ContextoChatAsync` | El contexto agrega "Avance del sprint: 62 % de los puntos terminados." calculado por el backend |

## Impacto en contrato de API, base de datos o prompts

- **API:** sin cambios. `EstimacionSugeridaDto.justificacion` sigue llegando siempre con texto.
- **Base de datos:** sin cambios.
- **Prompts:** nueva versión `estimar.v2.md`; el contexto del chat agrega una línea.

## Alternativas

- **Solo cambiar la plantilla:** arregla la causa, pero un modelo de 3B puede volver a dejar el campo vacío y la demo fallaría con 502.
- **Solo aceptar la justificación vacía:** quita el 502, pero la mayoría de las estimaciones llegarían sin explicación.
- **Pedirle al modelo que calcule mejor el porcentaje:** poco fiable con un modelo pequeño; calcularlo en el backend es exacto.

## Evidencia de pruebas

Ejecutado el 2026-12-12 sobre `develop` con los PR de los Módulos B y C ya integrados (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 229 | 229 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

Pruebas nuevas:
- `FilePromptRepositoryTests`: `estimar.v2` carga y usa exactamente sus variables.
- `LlmRespuestaValidatorTests.Validar_EstimacionSinJustificacion_EsValidaYSeCompletaAlNormalizar`.
- `AsistenteIaServiceTests.SugerirEstimacion_SinJustificacion_NoReintentaYUsaElTextoPorDefecto`: una sola llamada al modelo y el prompt ya no contiene el ejemplo vacío.
- `AsistenteIaServiceTests.Chat_ConSprintActivo_IncluyeElPorcentajeDeAvanceCalculado`: 13 de 21 puntos dan "62 %".

**Verificación manual (2026-12-12):** en la app, con Ollama y los usuarios demo, "Sugerir estimación" funcionó en 3 historias (puntos con justificación, sin 502), la estimación aceptada se aplicó, el chat respondió con el avance real de 38 % y la generación de historias siguió funcionando: 5 de 5 ✅ (`docs/12-log-pruebas.md`, sección 2.2).

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
