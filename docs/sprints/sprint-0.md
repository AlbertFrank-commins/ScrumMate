# Sprint 0 · Fundación

**Meta:** equipo y repositorio listos.

## Planificación

| Integrante | Compromiso |
| --- | --- |
| Albert | Solución con 4 capas, /health, Swagger, ADR-001 y ADR-004 |
| Eliana | Vite + Tailwind + ESLint, componentes UI base, mockups |
| Ezequiel | Repo, ramas protegidas, plantillas, ci.yml, Compose con db y ollama, ADR-003 |

## Resultado

| Integrante | Entregado |
| --- | --- |
| Albert | Esqueleto completo del repositorio (backend, frontend, k8s, workflows y documentos con TODO por integrante), API base con /health y Swagger |
| Eliana | Componentes UI base, formato y permisos |
| Ezequiel | Docker Compose funcionando con db, api, web y ollama; Nginx redirige /api a la API (PR #9); guía de despliegue; CODEOWNERS; ADR-003 |

## Retrospectiva

- **Qué salió bien:**
  - El esqueleto con TODO por integrante dejó claro qué le toca a cada uno.
  - El CI funcionó desde el primer PR: backend, frontend, docker y docs en verde.
  - La aplicación se levanta completa con un solo comando (`docker compose up`).
- **Qué mejorar:**
  - Las ramas `main` y `develop` todavía no están protegidas: hubo un PR que entró directo a `main` y se tuvo que revertir, y varios merges a `develop` sin aprobación registrada.
  - Las revisiones se dieron por WhatsApp y no quedaron registradas en GitHub.
  - El repositorio no tenía las etiquetas del equipo (`modulo:A`, `modulo:B`, `modulo:C`…).
- **Acciones:**
  1. Albert activa el ruleset de protección de `main` y `develop` (PR obligatorio, 1 aprobación, CI en verde).
  2. Toda revisión se aprueba con el botón **Approve** del PR, no solo por mensaje.
  3. Ezequiel crea las etiquetas y las aplica a issues y PR.
