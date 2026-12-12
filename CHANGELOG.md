# Historial de versiones

Todas las versiones de ScrumMate. El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y las versiones siguen [SemVer](https://semver.org/lang/es/). Cada versión es una línea base (`docs/11-lineas-base.md`): un tag sobre `main` con su GitHub Release.

## [Sin publicar]

Nada todavía: todo lo de `develop` entró en `v1.0.0`.

## [1.0.0] — 2026-12-12

Línea base LB-3 Producto: versión final de la entrega (PR de `release/1.0.0` a `main`, tag `v1.0.0`). Backend 229 + 31, frontend 100 y E2E 6 ✅.

### Corregido
- **#27:** un clic en una historia del backlog abre su detalle; el arrastre empieza al mover 5 px, igual que en el tablero Kanban. E2E-02 vuelve a usar el clic (`5e67f79`, RFC-B-03).

### Agregado
- Reprueba en la app de A-01 y A-02: 5 de 5 correctas (`9ed18e5`, RFC-A-16; `docs/12-log-pruebas.md`, sección 2.2).
- Documentos cerrados después de la integración: registro de líneas base (`docs/11`), informe final actualizado (`docs/13`), métricas confirmadas en el PRD y nota de migraciones del doc 05 (`87861e4`, RFC-A-17).
- Acta del Sprint 4, votación final de los RFC abiertos, línea base LB-3 en el doc 11 e informe final de gestión de configuración cerrado (RFC-A-18).

## [0.3.0] — 2026-12-12

Línea base LB-2: integración de los tres módulos (PR #30, tag sobre `5f146c3`).

### Agregado
- **Módulo A:**
  - Pruebas de integración contra PostgreSQL real con Testcontainers (31 pruebas) y `/health/ready` con PostgreSQL (`4607d74`, RFC-A-10).
  - Datos de demostración: usuarios `po@`, `sm@` y `dev@demo.scrummate.local` (clave `Demo1234`) con el proyecto "ScrumMate (demo)" (`4a53c11`, RFC-A-11).
  - 50 pruebas unitarias nuevas; cobertura de Application de 59,4 % a 88,9 % y `verificar_cobertura.py` (`3fb1868`, RFC-A-12).
  - RFC retroactivos RFC-A-01 a A-09 y log de pruebas por commit (`fb4d540`).
  - Docs 04 y 05 completos (`aca7984`, RFC-A-13); ADR-001, 002 y 004 (`7337db3`, RFC-A-14); PRD, este historial e informe final en borrador (`2debce8`, RFC-A-15).
- **Módulo B:**
  - Contrato del frontend verificado contra la API y punto 9 de RFC-B-01 corregido (`722d2f5`).
  - Prueba manual con los usuarios demo: 13 de 14 funciones correctas (`e5a080e`).
  - Capturas de la app para la presentación en `design/capturas/` (`fc83ef0`).
- **Módulo C:**
  - Pruebas E2E con Playwright, E2E-01 a E2E-06: 6 ✅ y 1 omitida sin modelo en CI (`b11f254`, `1890067`, `ffc1d35`, `dba8531`, RFC-C-01).
  - Imagen de migraciones y Jobs de Kubernetes para migrar y descargar el modelo (`1ec89d2`, `3a1d3a3`, `69d88e6`, RFC-C-02).
  - Despliegue en kind con prueba de salud en cada merge a `develop` (`a60b51e`) y release automatizado con imágenes, demo, E2E y GitHub Release (`4f1f5d0`, RFC-C-02).
  - Resultados de pruebas como artefactos y cobertura mínima del 70 % en el CI (`2405272`, `0c57909`, RFC-C-03).
  - Plan de implementación, guía de Kubernetes, ADR-006 kind, ADR-007 GitHub Actions y actas de los sprints 1 a 3 (RFC-C-04); RFC-C-05 retroactivo de Docker Compose y CI.
  - La plantilla de PR pide el RFC y la fila del log de pruebas (`6928836`).

### Corregido
- **A-01:** la estimación con IA respondía 502 porque la plantilla mostraba una justificación vacía; nueva plantilla `estimar.v2` y texto por defecto (`830eb44`, RFC-A-16).
- **A-02:** el chat calculaba mal el avance del sprint; el backend envía el porcentaje calculado (`830eb44`, RFC-A-16).
- **B-01 a B-06:** avisos que no se cerraban, formulario de criterios visible sin permiso, anuncio de arrastre en inglés, títulos ocultos en pantallas angostas, decimales y plurales (`a41f558`, RFC-B-02).

## [0.2.0] — 2026-12-05

Línea base LB-2: frontend completo y asistente de IA (PR #18, tag sobre `ec8a8bc`).

### Agregado
- **Frontend completo (Módulo B):** inicio de sesión, proyectos y miembros, backlog con épicas y criterios, sprints, tablero Kanban con arrastrar y soltar, reportes y paneles del asistente de IA con "Sugerido por IA"; 88 pruebas con Vitest (`ad87b66`, PR #12, RFC-B-01).

### Corregido
- Tipos y nulos del frontend alineados con la API publicada en `develop` (`9f58ef3`).

## [0.1.0] — 2026-12-05

Línea base LB-2: backend completo, Docker y CI/CD de los Sprints 0 a 2 (PR #17, tag sobre `25ada9a`).

### Agregado
- **Base del repositorio:** esqueleto con los 4 proyectos del backend, frontend, k8s, workflows y documentos por integrante (`5107a37`); líneas base y elementos de configuración (`eb5fd72`).
- **API (Módulo A):**
  - Base de la API: errores ProblemDetails, validación y JWT (`70487e4`, RFC-A-01).
  - Esquema de base de datos y migración inicial (`b84684d`, RFC-A-01).
  - Registro, inicio de sesión y usuario actual (`db7baef`, RFC-A-02).
  - Proyectos, miembros y roles con RN-09 (`5d00eed`, `fbcb2ce`, RFC-A-03).
  - Backlog: épicas, historias, criterios y estimación con RN-02 y RN-04 (`03fbcef`, RFC-A-04).
  - Sprints: planificar, iniciar y cerrar con RN-01, RN-03, RN-05, RN-06 y RN-08 (`fb7235e`, RFC-A-05).
  - Tablero Kanban, cambio de estado e historial con RN-07 (`31b18e2`, RFC-A-06).
  - Reportes: burndown, velocidad y resumen por estado (`85194ca`, RFC-A-07).
  - Conexión con Ollama, plantillas de prompts y `/ia/estado` (`5bba2f5`, RFC-A-08).
  - Asistente de IA: historias, criterios, estimación, resumen y chat SSE con RN-10 (`7652b0a`, RFC-A-09).
- **DevOps (Módulo C):**
  - Docker Compose con db, api, web y ollama; Nginx redirige `/api` a la API (`a2b18cf`, PR #9).
  - Publicación de imágenes en GHCR en cada merge a `develop` (`b4b51b5`) y reporte de cobertura en CI (`8280ea8`).
  - Guía de despliegue con Docker (`706778e`), plan de pruebas (`7d766ab`), ADR-003 Git Flow (`d7481a1`) y retrospectiva del Sprint 0 (`a4962a4`).

[Sin publicar]: https://github.com/AlbertFrank-commins/scrummate/compare/v1.0.0...develop
[1.0.0]: https://github.com/AlbertFrank-commins/scrummate/compare/v0.3.0...v1.0.0
[0.3.0]: https://github.com/AlbertFrank-commins/scrummate/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/AlbertFrank-commins/scrummate/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/AlbertFrank-commins/scrummate/releases/tag/v0.1.0
