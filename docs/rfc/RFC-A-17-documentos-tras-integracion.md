# RFC-A-17: Documentos cerrados después de integrar los tres módulos

- **Autor:** Albert (Módulo A), para todo el equipo
- **Módulos afectados:** A, B, C
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-12
- **Commits:** `docs: cerrar los documentos después de la integración de v0.3.0` (el hash queda en el PR)

## Problema

Varios documentos dependían de lo que integraran los Módulos B y C, y quedaron marcados "Por completar" o con datos viejos hasta que todo estuviera en `develop`. Con la línea base `v0.3.0` (PR #30) ya se pueden cerrar.

## Propuesta

| Documento | Cambio |
| --- | --- |
| `CHANGELOG.md` | Nueva versión `[0.3.0]` (2026-12-12) con lo de los tres módulos; "Sin publicar" queda solo con lo que falta para `v1.0.0` |
| `docs/11-lineas-base.md` § 6 | Registro de líneas base con `v0.1.0`, `v0.2.0` y `v0.3.0` (fecha, commit, PR y RFC incluidas); LB-0 y LB-1 anotadas como no etiquetadas |
| `docs/13-informe-gestion-configuracion.md` | Cifras al día (57 commits, 29 merges, 3 líneas base, 24 RFC, 7 ADR), RFC del Módulo C, conflicto de la integración y cómo se resolvió, estado real de los workflows, evidencias de B y C, auditoría para `v1.0.0` y lecciones de los tres módulos tomadas de las actas de sprint |
| `docs/01-prd.md` | "Entrega" pasa a implementado (kind y release) y las métricas llevan su resultado medido (por ejemplo, IA: historias en 18 s en la prueba manual) |
| `docs/05-base-de-datos.md` | La nota de migraciones fuera de Development se reemplaza por la solución adoptada: el Job `migraciones` con el bundle de EF Core (RFC-C-02) |
| `README.md` | "Pendientes conocidos" refleja lo real: E2E en el CI y el defecto #27 |

Solo queda **Por completar** lo que depende de `v1.0.0`: la línea base LB-3 y la entrada `[1.0.0]` del historial.

## Impacto en contrato de API, base de datos o prompts

Ninguno: solo documentación.

## Alternativas

- **Esperar a `v1.0.0` para actualizar todo:** el equipo y el docente verían documentos que contradicen el código integrado hasta el último día.
- **Que cada módulo actualice su parte del informe:** genera más conflictos en los documentos compartidos, que es justo lo que pasó al integrar B y C.

## Evidencia de pruebas

Ejecutado el 2026-12-12 sobre `develop` en `30a0ba8` (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 229 | 229 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

**Verificación manual:** cada cifra, hash, tag y número de PR se comprobó con `git log`, `git tag` y `git shortlog`; los resultados de la prueba manual y de las E2E se copiaron de las secciones 2.1 y 3 del log. Los enlaces relativos nuevos existen.

**Pendiente de confirmar:** que el workflow `release` de `v0.3.0` terminó en verde (el informe lo marca para enlazar la ejecución).

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR; Ezequiel revisa en especial el registro de líneas base (doc 11) y la sección 6 del informe._
