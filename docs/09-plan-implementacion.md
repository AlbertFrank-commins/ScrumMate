# Plan de implementación

**Responsable:** Ezequiel · **Versión:** 1.0 · **Fecha:** 2026-12-05

Este plan describe cómo pasa una versión de ScrumMate desde el código hasta el entorno de demo, cómo se comprueba que funciona y cómo se vuelve atrás si algo falla.

## Entornos

| Entorno | Para qué | Dónde corre | Cómo se actualiza | Imágenes |
| --- | --- | --- | --- | --- |
| Local | Desarrollo diario de cada integrante | Docker Compose en la computadora de cada uno | `docker compose up -d --build` | Construidas en la máquina |
| Staging | Probar lo integrado en `develop` antes del cierre del sprint | Clúster kind dentro de GitHub Actions (overlay `k8s/overlays/staging`) | Automático en cada merge a `develop` (`cd-staging.yml`) | `ghcr.io/albertfrank-commins/scrummate-*:develop` |
| Demo | Revisión del sprint y presentación final | Clúster kind en la computadora de la demo (overlay `k8s/overlays/demo`) | Al crear un tag `vX.Y.Z` en `main` (`release.yml`) y luego `kubectl apply -k` en la máquina de la demo | `ghcr.io/albertfrank-commins/scrummate-*:vX.Y.Z` |

Componentes que se despliegan en Kubernetes: PostgreSQL 16 (StatefulSet), Ollama con `qwen2.5:3b`, la API (.NET 8), la web (Nginx), un Ingress y los Jobs `migraciones` y `ollama-modelo`.

## Pasos de despliegue

**1. Preparar la versión (cierre del sprint)**

1. Confirmar que `develop` tiene el CI en verde y que el último "CD staging" pasó.
2. Abrir un PR de `develop` hacia `main` con el título `Línea base vX.Y.Z` (ver `docs/11-lineas-base.md`).
3. Los tres integrantes aprueban el PR y se fusiona.
4. Crear el tag sobre `main`: `git tag -a vX.Y.Z -m "Sprint N"` y `git push origin vX.Y.Z`.
5. `release.yml` publica las imágenes con la versión, despliega el overlay demo en kind, ejecuta Playwright y crea el GitHub Release.

**2. Desplegar en la computadora de la demo**

1. Crear el clúster: `kind create cluster --name scrummate --config k8s/kind-config.yaml`.
2. Instalar ingress-nginx (solo la primera vez).
3. Crear el namespace y el secreto con las claves reales.
4. Actualizar la etiqueta en `k8s/overlays/demo/kustomization.yaml` si la versión cambió.
5. Borrar los Jobs anteriores: `kubectl -n scrummate delete job migraciones ollama-modelo --ignore-not-found`.
6. Aplicar: `kubectl apply -k k8s/overlays/demo`.
7. Esperar las migraciones: `kubectl -n scrummate wait --for=condition=complete job/migraciones --timeout=300s`.
8. Esperar la API y la web: `kubectl -n scrummate rollout status deploy/api` y `deploy/web`.

Los comandos completos están en `docs/10-guia-despliegue.md`, sección "Kubernetes con kind".

## Verificación

| Verificación | Cómo | Resultado esperado |
| --- | --- | --- |
| Pods | `kubectl -n scrummate get pods` | Todos `Running`; los Jobs en `Completed` |
| Salud de la API | `kubectl -n scrummate port-forward svc/api 8081:8080` y `curl localhost:8081/health` | `Healthy` |
| Dependencias | `curl localhost:8081/health/ready` | `Healthy` (Ollama responde) |
| Modelo de IA | `kubectl -n scrummate logs job/ollama-modelo` | Termina con `success` |
| Web | Abrir http://scrummate.local o el port-forward a `svc/web` | Carga la pantalla de inicio de sesión |
| Flujo completo | Pruebas E2E con `BASE_URL` apuntando a la demo | Escenarios del sprint en verde |
| Ensayo | Recorrer el guion de la demo: registro, proyecto, backlog con IA, sprint, Kanban, reportes | Sin errores visibles |

## Plan de rollback

Una versión se revierte si falla la verificación, si la API no responde `Healthy` en 5 minutos o si aparece un bug con etiqueta `prioridad:alta` durante el ensayo.

1. **Volver a la imagen anterior (rápido):**
   ```bash
   kubectl -n scrummate rollout undo deploy/api
   kubectl -n scrummate rollout undo deploy/web
   ```
2. **Volver a una versión etiquetada:** cambiar `newTag` en `k8s/overlays/demo/kustomization.yaml` a la versión anterior (por ejemplo `v0.2.0`) y volver a aplicar con `kubectl apply -k k8s/overlays/demo`.
3. **Base de datos:** las migraciones de EF Core solo agregan cambios. Si una migración rompe datos, se restaura el respaldo previo:
   ```bash
   # Respaldo antes de cada despliegue
   kubectl -n scrummate exec statefulset/postgres -- pg_dump -U scrummate scrummate > respaldo.sql
   # Restaurar
   kubectl -n scrummate exec -i statefulset/postgres -- psql -U scrummate scrummate < respaldo.sql
   ```
4. **En el código:** revertir el PR en GitHub (botón **Revert**), lo que genera un PR nuevo hacia `develop` que pasa por el flujo normal.
5. Registrar el incidente como issue `tipo:bug` y anotarlo en el acta del sprint.
