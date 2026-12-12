# Sprint 4 · Integración y entrega final

**Meta:** los tres módulos integrados en `develop`, probados de punta a punta y publicados como `v1.0.0`.

> Acta redactada por Albert a partir de los PR, el log de pruebas y los RFC del sprint; la revisa Ezequiel como Scrum Master.

## Planificación

| Integrante | Compromiso |
| --- | --- |
| Albert | Datos de demostración, cobertura de Application sobre el 70 %, docs 04 y 05, ADR-001, 002 y 004, borradores del PRD, historial e informe final; corregir lo que encuentren las pruebas en el backend |
| Eliana | Prueba manual de todas las pantallas con los usuarios demo, corregir sus defectos, capturas para la presentación y cerrar RFC-B-01 |
| Ezequiel | E2E-03 a E2E-06, resultados de pruebas como artefacto en el CI, RFC del Módulo C e integrar su rama en `develop` |

## Resultado

| Integrante | Entregado |
| --- | --- |
| Albert | Datos demo (RFC-A-11), cobertura de 59,4 % a 88,9 % (RFC-A-12), docs 04 y 05 (RFC-A-13), ADR y plantilla de PR (RFC-A-14), PRD, historial e informe (RFC-A-15), corrección de la IA A-01 y A-02 con reprueba 5 de 5 (RFC-A-16), documentos tras la integración (RFC-A-17), corrección de #27 en apoyo al Módulo B (RFC-B-03) y cierre de `v1.0.0` (RFC-A-18) |
| Eliana | Contrato del frontend verificado contra la API (RFC-B-01), prueba manual 13 de 14 funciones, corrección de B-01 a B-06 (RFC-B-02) y capturas en `design/capturas/`; integró su rama en `develop` (PR #25) |
| Ezequiel | E2E-01 a E2E-06 en verde en el CI (RFC-C-01), Jobs de migraciones y despliegue en kind (RFC-C-02), resultados de pruebas y cobertura mínima en el CI (RFC-C-03), documentación y actas (RFC-C-04 y C-05); integró su rama en `develop` (`5c55be7`) |
| Equipo | Versión `v0.3.0` en `main` (PR #30) y versión final `v1.0.0` |

**Pruebas al cierre** (sobre `develop` en `332cfd2`): backend 229 unitarias y 31 de integración ✅, frontend 100 ✅, E2E 6 ✅ y 1 omitida sin modelo en el CI. Defectos abiertos: ninguno.

## Retrospectiva

- **Qué salió bien:**
  - Cada cambio entró con su PR, su RFC y su fila en el log de pruebas, como se acordó en el Sprint 3.
  - Las pruebas de distinto nivel se complementaron: la prueba manual encontró A-01 y las E2E encontraron #27, que las pruebas unitarias no detectaban.
  - La integración de B y C solo tuvo 2 conflictos, ambos en documentos, y se resolvió sin perder trabajo ni reescribir historia.
- **Qué mejorar:**
  - Los Módulos B y C llegaron a `develop` el último día; las E2E y la integración se concentraron al final.
  - Los documentos compartidos (`docs/12-log-pruebas.md` y `docs/rfc/README.md`) generaron los conflictos.
  - Varios RFC quedaron "En discusión" hasta la entrega y se votaron juntos en RFC-A-18.
- **Acciones para la entrega:**
  1. Aprobar el PR de `release/1.0.0`, marcar el voto en RFC-A-18 y crear el tag `v1.0.0`.
  2. Confirmar en Actions que el workflow `release` de `v1.0.0` termina en verde.
  3. Albert confirma que el ruleset de protección de `main` y `develop` está activo.
  4. Ensayar la demo con el modelo descargado y caliente: inicio de sesión, backlog, sprint en el Kanban, reportes y asistente de IA.
