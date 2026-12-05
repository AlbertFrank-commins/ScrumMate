# Guía de despliegue

**Responsable:** Ezequiel

Esta guía explica cómo levantar ScrumMate desde cero en una computadora nueva.

## Requisitos

| Herramienta | Versión mínima | Para qué |
|---|---|---|
| Git | 2.40 | Clonar el repositorio |
| Docker Desktop (con WSL 2 en Windows) | 4.x, Compose v2 | Levantar los contenedores |
| Node.js | 20 | Solo si se trabaja el frontend sin Docker |
| .NET SDK | 8 o superior | Solo si se trabaja el backend sin Docker |
| kind y kubectl | — | Solo para el despliegue en Kubernetes |

En Windows hay que tener la virtualización activada (Administrador de tareas → Rendimiento → CPU → Virtualización: Habilitado) e instalar WSL con `wsl --install` antes de Docker Desktop.

Recomendado: 16 GB de RAM. El modelo de IA (qwen2.5:3b) necesita unos 4 GB libres.

## Docker Compose

### 1. Clonar y preparar

```bash
git clone https://github.com/AlbertFrank-commins/ScrumMate.git
cd ScrumMate
```

Crear el archivo de variables a partir de la plantilla (nunca se sube al repositorio):

| Terminal | Comando |
|---|---|
| PowerShell | `Copy-Item .env.example .env` |
| CMD | `copy .env.example .env` |
| Git Bash / Linux / macOS | `cp .env.example .env` |

### 2. Levantar los servicios

Sin el modelo de IA (más liviano, suficiente para trabajar):

```bash
docker compose up -d --build db api web
```

Con el modelo de IA (descarga unos 2 GB la primera vez):

```bash
docker compose up -d --build
```

La primera ejecución tarda entre 10 y 20 minutos porque descarga las imágenes base.

### 3. Verificar

```bash
docker compose ps
```

Los servicios `db`, `api`, `web` y `ollama` deben estar en estado `Up` y `db` en `healthy`.

| Dirección | Resultado esperado |
|---|---|
| http://localhost:5080/health | `Healthy` |
| http://localhost:5080/swagger | Documentación de la API |
| http://localhost:5173 | La aplicación web |
| http://localhost:5173/api/v1/proyectos | Error 401: confirma que Nginx envía `/api` a la API |

### 4. Comandos útiles

| Acción | Comando |
|---|---|
| Ver los logs de la API | `docker compose logs api --tail 50` |
| Reconstruir después de cambios | `docker compose up -d --build` |
| Apagar todo | `docker compose down` |
| Apagar y borrar la base de datos | `docker compose down -v` |

En Git Bash también existen los atajos del `Makefile`: `make up`, `make down`, `make logs`.

### Puertos

| Servicio | Puerto local | Puerto interno |
|---|---|---|
| web (Nginx) | 5173 | 80 |
| api | 5080 | 8080 |
| db (PostgreSQL) | 5432 | 5432 |
| ollama | 11434 | 11434 |

## Kubernetes con kind

### Herramientas

| Herramienta | Instalación en Windows (PowerShell) |
|---|---|
| kind | `winget install Kubernetes.kind` |
| kubectl | `winget install Kubernetes.kubectl` |

Docker Desktop debe estar abierto. Comprobar con `kind version` y `kubectl version --client`.

### 1. Crear el clúster

```bash
kind create cluster --name scrummate --config k8s/kind-config.yaml
kubectl apply -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/main/deploy/static/provider/kind/deploy.yaml
kubectl -n ingress-nginx wait --for=condition=ready pod --selector=app.kubernetes.io/component=controller --timeout=180s
```

### 2. Cargar las imágenes

Desde GHCR (las publica el pipeline):

```bash
docker pull ghcr.io/albertfrank-commins/scrummate-api:develop
docker pull ghcr.io/albertfrank-commins/scrummate-web:develop
docker pull ghcr.io/albertfrank-commins/scrummate-migraciones:develop
kind load docker-image --name scrummate ghcr.io/albertfrank-commins/scrummate-api:develop ghcr.io/albertfrank-commins/scrummate-web:develop ghcr.io/albertfrank-commins/scrummate-migraciones:develop
```

### 3. Crear el namespace y el secreto

Cambiar `CLAVE` por una contraseña real (nunca se sube al repositorio):

```bash
kubectl create namespace scrummate
kubectl -n scrummate create secret generic scrummate-secret \
  --from-literal=POSTGRES_PASSWORD=CLAVE \
  --from-literal=ConnectionStrings__Default="Host=postgres;Database=scrummate;Username=scrummate;Password=CLAVE" \
  --from-literal=Jwt__Secret=una-clave-larga-de-al-menos-32-caracteres
```

### 4. Desplegar

```bash
kubectl -n scrummate delete job migraciones ollama-modelo --ignore-not-found
kubectl apply -k k8s/overlays/staging
kubectl -n scrummate wait --for=condition=complete job/migraciones --timeout=300s
kubectl -n scrummate rollout status deploy/api --timeout=300s
kubectl -n scrummate rollout status deploy/web --timeout=300s
```

Para la demo se usa `k8s/overlays/demo` (imágenes con la versión, 2 réplicas de api y web).

### 5. Verificar

```bash
kubectl -n scrummate get pods
kubectl -n scrummate port-forward svc/web 8080:80
```

Abrir http://localhost:8080. Para usar el Ingress, agregar `127.0.0.1 scrummate.local` al archivo `C:\Windows\System32\drivers\etc\hosts` y abrir http://scrummate.local.

El modelo de IA se descarga en segundo plano con el Job `ollama-modelo`. Ver el avance con `kubectl -n scrummate logs -f job/ollama-modelo`.

### 6. Borrar el clúster

```bash
kind delete cluster --name scrummate
```

## Problemas comunes

| Problema | Causa | Solución |
|---|---|---|
| `docker` no se reconoce como comando | Docker Desktop no está instalado o no se ha reiniciado la terminal | Instalar Docker Desktop y abrir una terminal nueva |
| `env file ... .env not found` | No se creó el archivo `.env` | Copiar `.env.example` a `.env` (ver paso 1) |
| `Copy-Item` no se reconoce | La terminal es CMD, no PowerShell | Usar `copy .env.example .env` o cambiar la terminal a PowerShell |
| Un Job queda en `Error` o `CrashLoopBackOff` | PostgreSQL u Ollama todavía no estaban listos | Esperar: los Jobs reintentan solos. Ver el detalle con `kubectl -n scrummate logs job/<nombre>` |
| `ErrImageNeverPull` o `ImagePullBackOff` en kind | La imagen no se cargó en el clúster | Repetir el paso 2 (`kind load docker-image`) |
| `502 Bad Gateway` en `/api` | La API no arrancó | Revisar `docker compose logs api` |
| Un puerto ya está en uso | Otro programa usa 5173, 5080 o 5432 | Cerrar ese programa o cambiar el puerto en `docker-compose.yml` |
| La computadora se pone lenta | Ollama y Docker consumen mucha RAM | Levantar sin IA (`db api web`) o apagar con `docker compose down` |