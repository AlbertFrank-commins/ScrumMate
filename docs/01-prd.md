# PRD · Documento de requisitos del producto

**Responsable:** Todos · **Borrador:** Albert (2026-12-11) · **Actualizado:** 2026-12-12, con `v0.3.0` · **Revisan:** Eliana y Ezequiel

> Basado en la propuesta del proyecto entregada al docente (2026-11-21) y en lo implementado hasta `v0.3.0`. La columna "Resultado" se toma de la prueba manual del Módulo B, las E2E del Módulo C y el CI.

## Visión

ScrumMate es una aplicación web para que equipos pequeños gestionen sus proyectos con Scrum en un solo lugar: backlog, sprints, tablero Kanban y reportes. Su diferencial es un asistente de IA que corre en local y ayuda a escribir buenas historias de usuario, estimarlas y entender cómo va el sprint, sin enviar los datos del equipo a servicios externos.

## Problema

Los equipos pequeños, sobre todo los universitarios, gestionan sus proyectos con chats y hojas sueltas:

- Las tareas quedan mal definidas, sin criterios de aceptación ni estimación.
- Nadie sabe con certeza cómo va el sprint ni cuánto puede comprometer el equipo.
- Las herramientas profesionales (Jira, Azure Boards) son más complejas de lo que el equipo necesita, y los asistentes de IA en la nube envían los datos del proyecto fuera.

## Usuarios y roles

Equipos de 3 a 10 personas. Cada usuario tiene un rol **por proyecto** (puede ser PO en uno y Desarrollador en otro):

| Rol | Necesita | Puede hacer en ScrumMate |
| --- | --- | --- |
| Product Owner | Un backlog claro y priorizado | Crear y ordenar historias y épicas, gestionar miembros, generar historias y criterios con IA, aceptar sugerencias |
| Scrum Master | Saber si el sprint llega a su meta | Crear, planificar, iniciar y cerrar sprints; ver burndown y velocidad |
| Desarrollador | Saber qué hacer y registrar avance | Estimar (también con IA), tomar y mover historias en el tablero, marcar criterios |
| Cualquier miembro | Contexto del proyecto | Ver todo el proyecto, usar el chat del asistente y los reportes |

El detalle de las 31 historias de usuario (148 puntos, 8 épicas) está en [02-historias.md](02-historias.md); las reglas que aplican los roles, en [03-reglas-negocio.md](03-reglas-negocio.md).

## Alcance (MVP)

| Módulo | Funcionalidades | Estado en `develop` |
| --- | --- | --- |
| Autenticación y roles | Registro, inicio de sesión con JWT, roles PO, SM y Desarrollador por proyecto | Implementado |
| Proyectos y equipos | Crear proyectos, agregar miembros por su correo de cuenta, cambiar roles, siempre al menos un PO | Implementado |
| Product backlog | Épicas, historias, prioridad, puntos Fibonacci, criterios Dado/Cuando/Entonces, orden del backlog | Implementado |
| Sprints | Crear con fechas y meta (máx. 4 semanas), mover historias, iniciar (uno activo por proyecto) y cerrar | Implementado |
| Tablero Kanban | Por hacer, En progreso, En revisión, Hecho; arrastrar y soltar; historial de cambios | Implementado |
| Asistente IA | Generar historias desde una idea, criterios, estimación, resumen del sprint, chat del proyecto; todo se acepta antes de guardarse | Implementado |
| Reportes | Burndown del sprint, velocidad por sprint, historias por estado | Implementado |
| Entrega | Docker Compose en un comando, CI/CD con GitHub Actions, despliegue en Kubernetes (kind) | Implementado: Compose, CI, despliegue en kind en cada merge a `develop` y release automatizado ([RFC-C-02](rfc/RFC-C-02-despliegue-kind-y-release.md)) |

## Fuera de alcance

- App móvil nativa.
- Notificaciones por correo.
- Integración con Jira o GitHub Issues.
- Facturación, planes de pago y multi-idioma.
- Despliegue en la nube pública: basta Kubernetes local, salvo que el docente pida lo contrario.

## Métricas de éxito

| Métrica | Objetivo | Cómo se mide | Resultado a 2026-12-12 |
| --- | --- | --- | --- |
| Levantar el sistema completo | Un comando (`docker compose up`) en una PC nueva con Docker | Guía 10 seguida por alguien que no desarrolló el módulo | Cumplido: la prueba manual del Módulo B levantó todo con `docker compose up -d --build` |
| Funcionalidades del MVP | 7 de 7 módulos funcionando en la demo | Recorrido de la demo con los usuarios demo | 13 de 14 funciones en la prueba manual; la que fallaba (estimación con IA, A-01) se corrigió en RFC-A-16 y falta repetirla en la app |
| Calidad del backend | Cobertura de líneas de Application ≥ 70 % | `verificar_cobertura.py` en CI ([RFC-A-12](rfc/RFC-A-12-cobertura-application.md)) | Cumplido: 88,9 % con unitarias; el CI falla si baja del 70 % (RFC-C-03) |
| Pruebas | 0 pruebas fallidas en `main`; E2E-01 a E2E-06 en verde | Workflows `ci` y `e2e`, `docs/12-log-pruebas.md` | Cumplido: backend 229 + 31, frontend 99, E2E 6 ✅ (E2E-05 de IA se omite en CI sin modelo) |
| Respuesta de la IA | Sugerencia de historias en menos de 30 s con `qwen2.5:3b` en una laptop de 16 GB | Tiempo medido en la prueba manual y `duracion_ms` de `sugerencias_ia` | Cumplido en la prueba manual: historias 18 s, criterios 19 s, resumen 18 s, chat 12 s. El acta del Sprint 3 registra de 20 a 60 s en equipos más lentos: hay que tener el modelo descargado y caliente antes de la demo |
| Control humano de la IA | 100 % de lo generado pasa por Aceptar antes de guardarse (RN-10) | Pruebas de integración de RN-10 | Cumplido: pruebas de integración y prueba manual (aceptar 1 de 3 historias crea solo esa) |
| Trazabilidad de cambios | Cada cambio a `develop` con PR, RFC y fila en el log de pruebas | Índice `docs/rfc/README.md` y sección 5 del log | Cumplido desde el commit 12: 16 RFC del Módulo A, 2 del B y 5 del C |
