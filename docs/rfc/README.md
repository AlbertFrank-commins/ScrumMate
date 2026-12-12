# RFC (Request for Comments)

Un RFC por cada cambio que afecte al contrato de la API, a la base de datos, a los prompts o a más de un módulo. Se escribe con la plantilla `RFC-000-plantilla.md`, se discute en el PR y cada integrante marca su voto.

| RFC | Título | Módulo | Estado | Commit(s) |
| --- | --- | --- | --- | --- |
| [RFC-A-01](RFC-A-01-base-api-y-base-de-datos.md) | Base de la API y esquema de la base de datos | A | Aprobado (retroactivo) | `70487e4`, `b84684d` |
| [RFC-A-02](RFC-A-02-autenticacion.md) | Registro, inicio de sesión y usuario actual | A | Aprobado (retroactivo) | `db7baef` |
| [RFC-A-03](RFC-A-03-proyectos-y-miembros.md) | Proyectos, miembros y roles | A | Aprobado (retroactivo) | `5d00eed`, `fbcb2ce` |
| [RFC-A-04](RFC-A-04-backlog.md) | Backlog: épicas, historias, criterios y estimación | A | Aprobado (retroactivo) | `03fbcef` |
| [RFC-A-05](RFC-A-05-sprints.md) | Sprints: planificar, iniciar y cerrar | A | Aprobado (retroactivo) | `fb7235e` |
| [RFC-A-06](RFC-A-06-kanban.md) | Tablero Kanban, cambio de estado e historial | A | Aprobado (retroactivo) | `31b18e2` |
| [RFC-A-07](RFC-A-07-reportes.md) | Reportes: burndown, velocidad y resumen por estado | A | Aprobado (retroactivo) | `85194ca` |
| [RFC-A-08](RFC-A-08-ia-conexion-ollama.md) | IA: conexión con Ollama y plantillas de prompts | A | Aprobado (retroactivo) | `5bba2f5` |
| [RFC-A-09](RFC-A-09-ia-asistente.md) | IA: asistente (historias, criterios, estimación, resumen y chat) | A | Aprobado (retroactivo) | `7652b0a` |
| [RFC-A-10](RFC-A-10-pruebas-integracion.md) | Pruebas de integración contra PostgreSQL y salud de la base de datos | A | Integrado (votos en el PR #20) | `4607d74` |
| [RFC-A-11](RFC-A-11-datos-demo.md) | Datos de demostración (DbSeeder) | A | Integrado | `4a53c11` |
| [RFC-A-12](RFC-A-12-cobertura-application.md) | Cobertura mínima del 70 % en Application y resultados de pruebas en CI | A, C | Integrado | `3fb1868` |
| [RFC-A-13](RFC-A-13-documentacion-tecnica.md) | Especificación técnica y diseño de base de datos completos | A | Integrado | `aca7984` |
| [RFC-A-14](RFC-A-14-adr-y-plantilla-pr.md) | ADR-001, 002 y 004 y campo RFC en la plantilla de PR | A, B, C | Integrado | `7337db3` |
| [RFC-A-15](RFC-A-15-prd-changelog-informe.md) | Borradores del PRD, historial de versiones e informe final de gestión de configuración | A, B, C | Integrado | `2debce8` |
| [RFC-A-16](RFC-A-16-correcciones-ia-prueba-manual.md) | Correcciones de la IA de la prueba manual (A-01 estimación, A-02 avance en el chat) | A | Integrado · voto final en RFC-A-18 | `830eb44` |
| [RFC-A-17](RFC-A-17-documentos-tras-integracion.md) | Documentos cerrados después de integrar los tres módulos (v0.3.0) | A, B, C | Integrado · voto final en RFC-A-18 | `87861e4` |
| [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md) | Cierre de la versión v1.0.0: acta del Sprint 4, línea base LB-3 y votación final de los RFC | A, B, C | En votación (se aprueba con el PR de `release/1.0.0`) | este PR |
| [RFC-B-01](RFC-B-01-frontend-modulo-b.md) | Frontend completo del Módulo B | A, B, C | Integrado · voto final en RFC-A-18 | `ad87b66`, `9f58ef3` |
| [RFC-B-02](RFC-B-02-correcciones-prueba-manual.md) | Correcciones del frontend encontradas en la prueba manual (B-01 a B-06) | B | Integrado · voto final en RFC-A-18 | `a41f558` |
| [RFC-B-03](RFC-B-03-clic-en-el-backlog.md) | Un clic en el backlog abre la historia (defecto #27) | B, C | Integrado · voto final en RFC-A-18 | `5e67f79` |
| [RFC-C-01](RFC-C-01-pruebas-e2e.md) | Pruebas E2E con Playwright (E2E-01 a E2E-06) | C | Integrado · voto final en RFC-A-18 | `b11f254`, `1890067`, `ffc1d35`, `dba8531` |
| [RFC-C-02](RFC-C-02-despliegue-kind-y-release.md) | Despliegue en kind, migraciones como Job y release automatizado | C | Integrado · voto final en RFC-A-18 | `1ec89d2`, `3a1d3a3`, `69d88e6`, `a60b51e`, `4f1f5d0` |
| [RFC-C-03](RFC-C-03-resultados-pruebas-en-ci.md) | Resultados de pruebas como artefacto y cobertura mínima en el CI | A, C | Integrado · voto final en RFC-A-18 | `2405272`, `0c57909` |
| [RFC-C-04](RFC-C-04-documentacion-modulo-c.md) | Documentación del Módulo C y actas de sprint | C | Integrado · voto final en RFC-A-18 | `0e8bf71`, `6732ecb`, `c37cb65`, `d5443dd` |
| [RFC-C-05](RFC-C-05-docker-compose-y-ci.md) | Docker Compose, Nginx, cobertura y publicación en GHCR | C | Aprobado (retroactivo) | PR #9 y PR #15 |

**Numeración:** `RFC-<módulo>-<número>`. Los siguientes del Módulo A empiezan en RFC-A-18 y los del Módulo C en RFC-C-06.
