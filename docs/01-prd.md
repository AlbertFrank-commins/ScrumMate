# PRD · Documento de requisitos del producto

**Responsable:** Todos · **Borrador:** Albert (2026-12-11) · **Revisan:** Eliana y Ezequiel

> Basado en la propuesta del proyecto entregada al docente (2026-11-21) y en lo implementado hasta `develop`. Las métricas marcadas como **Objetivo** las confirma el equipo antes de la línea base v1.0.0.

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
| Entrega | Docker Compose en un comando, CI/CD con GitHub Actions, despliegue en Kubernetes (kind) | Compose y CI listos; despliegue en kind pendiente (Módulo C) |

## Fuera de alcance

- App móvil nativa.
- Notificaciones por correo.
- Integración con Jira o GitHub Issues.
- Facturación, planes de pago y multi-idioma.
- Despliegue en la nube pública: basta Kubernetes local, salvo que el docente pida lo contrario.

## Métricas de éxito

| Métrica | Objetivo | Cómo se mide |
| --- | --- | --- |
| Levantar el sistema completo | Un comando (`docker compose up`) en una PC nueva con Docker | Guía 10 seguida por alguien que no desarrolló el módulo |
| Funcionalidades del MVP | 7 de 7 módulos funcionando en la demo | Recorrido de la demo con los usuarios demo |
| Calidad del backend | Cobertura de líneas de Application ≥ 70 % | `verificar_cobertura.py` en CI ([RFC-A-12](rfc/RFC-A-12-cobertura-application.md)); hoy 88,9 % |
| Pruebas | 0 pruebas fallidas en `main`; E2E-01 a E2E-06 en verde | Workflows `ci` y `e2e`, `docs/12-log-pruebas.md` |
| Respuesta de la IA | **Objetivo:** sugerencia de historias en menos de 30 s con `qwen2.5:3b` en una laptop de 16 GB | Columna `duracion_ms` de `sugerencias_ia` durante el ensayo de la demo |
| Control humano de la IA | 100 % de lo generado pasa por Aceptar antes de guardarse (RN-10) | Pruebas de integración de RN-10 |
| Trazabilidad de cambios | Cada cambio a `develop` con PR, RFC y fila en el log de pruebas | Índice `docs/rfc/README.md` y sección 5 del log |
