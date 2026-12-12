# RFC-C-02: Despliegue en kind, migraciones como Job y release automatizado

- **Autor:** Ezequiel (Módulo C)
- **Módulos afectados:** C (usa la imagen de A y de B), A (bundle de migraciones de EF Core)
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-05
- **Commits:**
  - `1ec89d2` feat(docker): crear la imagen que aplica las migraciones
  - `3a1d3a3` feat(k8s): Jobs para las migraciones y para descargar el modelo de IA
  - `69d88e6` chore(k8s): agregar la imagen de migraciones a staging y demo
  - `a60b51e` ci: desplegar en kind con prueba de salud en cada merge a develop
  - `4f1f5d0` ci: automatizar el release con imágenes, demo, pruebas E2E y GitHub Release

## Problema

`cd-staging.yml` solo imprimía "TODO desplegar en kind" y `release.yml` solo creaba la página de la Release. Además, en Kubernetes la API corre en modo `Production` y **no aplica las migraciones** al arrancar, así que la base de datos quedaba vacía.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Imagen `scrummate-migraciones` | Nueva etapa `migraciones` del `backend/Dockerfile`: empaqueta las migraciones con `dotnet ef migrations bundle` |
| Job `migraciones` | Aplica las migraciones antes de actualizar la API (`k8s/base/jobs.yaml`) |
| Job `ollama-modelo` | Descarga `qwen2.5:3b` en el volumen de Ollama (equivale a `ollama-init` de Compose) |
| `cd-staging.yml` | Publica `api`, `web` y `migraciones` en GHCR (`develop` y `sha-…`), crea un clúster kind, carga las imágenes, crea el secreto, aplica `k8s/overlays/staging`, espera las migraciones y el rollout y hace la prueba de humo a `/health` |
| `release.yml` | Con un tag `vX.Y.Z`: publica las imágenes con la versión y `latest`, despliega `k8s/overlays/demo` en kind, corre Playwright contra la demo y crea la GitHub Release con las notas |

Los secretos se generan en cada ejecución con `openssl rand` y nunca se guardan en el repositorio.

## Impacto en contrato de API, base de datos o prompts

- **API:** Ninguno.
- **Base de datos:** Ninguno en el esquema. Cambia **cómo** se aplican las migraciones en Kubernetes (Job en vez de al arrancar).
- **Prompts:** Ninguno.

## Alternativas

- **Migrar al arrancar la API también en producción:** con 2 réplicas, las dos intentarían migrar a la vez.
- **initContainer en el Deployment de la API:** se repetiría en cada reinicio de cada réplica.
- **Ingress en el CI:** se reemplazó por `kubectl port-forward` para la prueba de humo; el Ingress queda para la demo local.

## Evidencia de pruebas

- Imagen de migraciones probada en local el 2026-12-05: `docker build --target migraciones` y ejecución contra la base de Compose, con resultado correcto.
- Sintaxis YAML de los manifiestos y de los workflows validada antes de subir.
- La ejecución real de `CD staging` en kind queda en la pestaña Actions al fusionar este PR (ver `docs/12-log-pruebas.md`, sección 5).

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [x] Ezequiel
