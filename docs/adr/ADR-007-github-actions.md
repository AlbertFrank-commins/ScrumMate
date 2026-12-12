# ADR-007: CI/CD con GitHub Actions y GHCR

- **Estado:** Aceptado
- **Fecha:** 2026-12-05
- **Autor:** Ezequiel

## Contexto

El repositorio está en GitHub y la materia evalúa que cada cambio pase por un pipeline automático: compilar, probar, construir imágenes y desplegar. Necesitamos una herramienta gratuita, integrada con los Pull Requests y con un registro donde guardar las imágenes Docker de cada versión.

## Decisión

Usamos **GitHub Actions** para CI/CD y **GitHub Container Registry (GHCR)** para las imágenes.

| Workflow | Cuándo corre | Qué hace |
| --- | --- | --- |
| `ci.yml` | Cada PR y cada push a `develop` y `main` | Backend: restore, formato, build, pruebas y reporte de cobertura. Frontend: lint, tipos, pruebas y build. Docker: construye las imágenes `api` y `web` |
| `docs.yml` | PR que cambian documentos | Revisa los enlaces de los archivos Markdown |
| `cd-staging.yml` | Cada merge a `develop` | Publica `scrummate-api`, `scrummate-web` y `scrummate-migraciones` con las etiquetas `develop` y `sha-<commit>`, y despliega el overlay `staging` en kind con una prueba de humo a `/health` |
| `release.yml` | Al crear un tag `vX.Y.Z` en `main` | Publica las imágenes con la etiqueta de la versión y `latest`, despliega el overlay `demo` en kind, ejecuta las pruebas E2E y crea el GitHub Release |
| `e2e.yml` | Manual y cada noche | Ejecuta la suite completa de Playwright contra Docker Compose |

Los checks `backend`, `frontend` y `docker` son obligatorios para fusionar en `develop` y `main` (ver ADR-003). Las imágenes se autentican con el `GITHUB_TOKEN` del propio workflow, sin secretos adicionales.

## Alternativas consideradas

- **GitLab CI:** obligaría a mover o duplicar el repositorio.
- **Jenkins:** necesita un servidor propio que alguien del equipo tendría que mantener encendido.
- **Azure DevOps Pipelines:** es potente, pero separa el pipeline de los PR de GitHub y requiere otra cuenta.
- **Docker Hub como registro:** tiene límites de descargas y necesita un token aparte; GHCR usa los mismos permisos del repositorio.

## Consecuencias

**Positivas**

- El resultado del pipeline aparece en cada PR y bloquea el merge si algo falla.
- Cada imagen queda enlazada al commit que la generó (`sha-<commit>`), lo que facilita volver a una versión anterior.
- No hay servidores que mantener.

**Negativas**

- Los minutos gratuitos de GitHub Actions son limitados; los jobs con kind y Playwright son los más lentos.
- Como el repositorio está en una cuenta personal, el nombre del registro (`ghcr.io/albertfrank-commins`) depende de la cuenta de Albert.
- Los archivos de `.github/` solo los modifica el Módulo C (CODEOWNERS pide su revisión).
