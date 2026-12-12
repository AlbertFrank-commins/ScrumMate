# Sprint 1 · Núcleo

**Meta:** usuarios y proyectos funcionando.

## Planificación

| Integrante | Compromiso |
| --- | --- |
| Albert | Entidades, migración inicial, autenticación JWT, CRUD de proyectos, miembros y backlog, reglas RN-02, RN-04 y RN-09 |
| Eliana | Login, registro, rutas protegidas, pantalla de proyectos, backlog con ordenamiento, guía UI/UX |
| Ezequiel | Dockerfiles de api y web, Docker Compose completo, CI con las pruebas de ambos módulos |

## Resultado

| Integrante | Entregado |
| --- | --- |
| Albert | Base de la API, base de datos, login, proyectos y miembros (PR #4); épicas, historias, criterios y estimación (PR #5) |
| Eliana | Componentes UI base, autenticación y rutas protegidas en su rama `feature/modulo-b-frontend` (PR #1 y #6 cerrados para reorganizar el trabajo) |
| Ezequiel | Compose completo con db, api, web y ollama; Nginx redirige `/api` a la API; `.dockerignore`; guía de despliegue (PR #9). CI con 4 checks en verde |

## Retrospectiva

- **Qué salió bien:**
  - La aplicación se levanta completa con `docker compose up` y el frontend llega a la API a través de Nginx.
  - El backend avanzó más rápido de lo planificado.
  - Todos los PR pasaron el CI antes de fusionarse.
- **Qué mejorar:**
  - El frontend no llegó a `develop` en este sprint; quedó en la rama del Módulo B.
  - Los PR se fusionaron sin aprobación registrada en GitHub.
  - El issue #8 no se cerró solo porque `Closes #` solo actúa cuando el cambio llega a `main`.
- **Acciones:**
  1. Eliana abre el PR del frontend hacia `develop` en cuanto esté listo.
  2. Cada PR espera el botón **Approve** de otro integrante antes del merge.
  3. Ezequiel hace el primer release (`v0.1.0`) para que `main` refleje el avance.
