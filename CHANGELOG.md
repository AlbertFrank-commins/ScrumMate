# Historial de versiones

Todas las versiones de ScrumMate. El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y las versiones siguen [SemVer](https://semver.org/lang/es/). Cada versión es una línea base (`docs/11-lineas-base.md`): un tag sobre `main` con su GitHub Release.

## [Sin publicar] — camino a v1.0.0

En `develop`, todavía no en `main`.

### Agregado
- Pruebas de integración contra PostgreSQL real (Testcontainers): 31 pruebas que cubren RN-01 a RN-10, el chat SSE y la IA simulada (`4607d74`, RFC-A-10).
- `/health/ready` revisa PostgreSQL además de Ollama y responde 503 si la base no contesta (`4607d74`, RFC-A-10).
- Datos de demostración: usuarios `po@`, `sm@` y `dev@demo.scrummate.local` (clave `Demo1234`) con el proyecto "ScrumMate (demo)", activados con `Demo:Sembrar` solo en Development (`4a53c11`, RFC-A-11).
- 50 pruebas unitarias nuevas; cobertura de Application de 59,4 % a 88,9 % y `backend/scripts/verificar_cobertura.py` con `make cobertura` (`3fb1868`, RFC-A-12).
- RFC retroactivos RFC-A-01 a A-09 y log de pruebas por commit (`fb4d540`).
- Documentación técnica completa: docs 04 (arquitectura, flujo de IA, seguridad, configuración) y 05 (ER, diccionario, índices, migraciones) (`aca7984`, RFC-A-13).
- ADR-001 PostgreSQL, ADR-002 Ollama local y ADR-004 Clean Architecture aceptados, con los commits donde se aplicaron (`7337db3`, RFC-A-14).
- Sección "RFC y evidencia de pruebas" en la plantilla de PR (`7337db3`).
- PRD, este historial y el informe final de gestión de configuración (borradores para el equipo).

### Pendiente para v1.0.0
- Pruebas E2E reales (hoy en `test.fixme`), despliegue en kind y `release.yml` completo (Módulo C).
- Aplicar migraciones fuera de Development antes de desplegar en Kubernetes (ver `docs/05-base-de-datos.md`).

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

[Sin publicar]: https://github.com/AlbertFrank-commins/scrummate/compare/v0.2.0...develop
[0.2.0]: https://github.com/AlbertFrank-commins/scrummate/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/AlbertFrank-commins/scrummate/releases/tag/v0.1.0
