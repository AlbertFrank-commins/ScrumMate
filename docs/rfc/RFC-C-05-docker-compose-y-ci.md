# RFC-C-05: Docker Compose, Nginx, cobertura y publicación en GHCR

- **Autor:** Ezequiel (Módulo C)
- **Módulos afectados:** C, B (`frontend/nginx.conf`)
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-02 y 2026-12-04 · **RFC redactado:** 2026-12-10
- **Commits:**
  - PR #9 (merge `754b115`): `a2b18cf` fix(docker), `82beb50` chore(docker), `706778e` docs
  - PR #15 (merge `1638fb8`): `9b1f753` CODEOWNERS, `d7481a1` ADR-003, `a4962a4` retro Sprint 0, `7d766ab` plan de pruebas, `8280ea8` cobertura, `b4b51b5` GHCR, `2f8ae04` registro en k8s
- **Incluido en:** `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit.

## Problema

Dentro de Docker la web no llegaba a la API; el build copiaba `node_modules` y `bin`; el CI no mostraba la cobertura; las imágenes no se publicaban en ningún registro y CODEOWNERS tenía usuarios inventados.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| `frontend/nginx.conf` | Envía `/api/` a `http://api:8080`, sin buffer para el streaming del chat (SSE) |
| `.dockerignore` | Excluye `bin`, `obj`, `node_modules`, `dist`, `.git` y `.env` del contexto de build |
| `ci.yml` | Reporte de cobertura del backend (resumen en el job y artefacto HTML) |
| `cd-staging.yml` | Publica `scrummate-api` y `scrummate-web` en `ghcr.io/albertfrank-commins` en cada merge a `develop` |
| `CODEOWNERS` | Dueños reales por carpeta; pide la revisión automáticamente |
| Documentos | ADR-003 (Git Flow), plan de pruebas, retrospectiva del Sprint 0, guía de despliegue con Docker |

## Impacto en contrato de API, base de datos o prompts

- **API / Base de datos / Prompts:** Ninguno.

## Alternativas

- **Llamar a la API por `localhost:5080` desde el navegador:** necesitaría CORS y no funcionaría igual en Kubernetes, donde el servicio también se llama `api`.

## Evidencia de pruebas

- PR #9 y PR #15: los 4 checks del CI en verde (backend, frontend, docker, docs).
- Verificación manual (2026-12-02): `db`, `api`, `web` y `ollama` en `Up`; `/health` → `Healthy`; `localhost:5173/api/v1/proyectos` → 401 desde la API.
- `CD staging` #9 a #12 en verde, con las imágenes publicadas.
- Prueba completa por la web el 2026-12-05: registro, proyecto, miembros, historias, sprint, Kanban, burndown, cierre y velocidad respondieron correctamente; RN-01, RN-06 y RN-07 bloquearon lo que debían.

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [x] Ezequiel
