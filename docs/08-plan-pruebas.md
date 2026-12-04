# Plan de pruebas

**Responsable:** Ezequiel · **Versión:** 1.0 · **Fecha:** 2026-12-04

## Alcance

El plan cubre las pruebas de ScrumMate en sus tres capas: backend (API, dominio y reglas de negocio), frontend (componentes y permisos de la interfaz) y la aplicación completa desplegada con Docker Compose o Kubernetes.

**Dentro del alcance**

- Reglas de negocio RN-01 a RN-10.
- Endpoints de la API (`/api/v1`) contra una base de datos PostgreSQL real.
- Componentes principales del frontend: Kanban, backlog, formularios, panel de IA y rutas protegidas.
- Flujos completos de usuario en el navegador (E2E-01 a E2E-06).
- Construcción de las imágenes Docker y arranque de los servicios.

**Fuera del alcance**

- Calidad de las respuestas del modelo de IA (solo se prueba que el formato JSON sea válido y que se valide).
- Pruebas de carga y rendimiento.
- Navegadores distintos de Chromium y pantallas menores de 1024 px.

## Tipos de prueba

| Tipo | Qué se prueba | Herramienta | Dónde corre | Responsable | Meta |
| --- | --- | --- | --- | --- | --- |
| Unitarias de dominio | Cada regla RN-01 a RN-10, con un caso que pasa y uno que falla | xUnit + FluentAssertions | CI en cada PR | Albert | 100 % de las reglas |
| Unitarias de handlers | Casos de uso con repositorios simulados | xUnit + Moq | CI en cada PR | Albert | Cobertura ≥ 70 % en Application |
| Integración | Endpoints contra PostgreSQL real y `FakeLlmProvider` | WebApplicationFactory + Testcontainers | CI en cada PR | Albert | Un test por endpoint principal |
| IA | Validación del JSON del modelo y reintento | xUnit + respuestas grabadas | CI en cada PR | Albert | Todos los tipos de sugerencia |
| Frontend | Permisos, formateadores, validaciones y componentes | Vitest + React Testing Library + MSW | CI en cada PR | Eliana | Cobertura ≥ 60 % en `components/` y `lib/` |
| Construcción | Que las imágenes `api` y `web` compilen | Docker | CI en cada PR | Ezequiel | Las dos imágenes construyen |
| Humo | Que la API responda `Healthy` después de desplegar | curl a `/health` | CD a staging | Ezequiel | Responde en menos de 2 minutos |
| Extremo a extremo (E2E) | Flujos completos en el navegador | Playwright (Chromium) | Manual, nocturna y en cada release | Ezequiel | Los 6 escenarios en verde |

## Casos (E2E-01 a E2E-06)

Todos corren contra la aplicación levantada con Docker Compose (`http://localhost:5173`). Cada prueba crea sus propios datos con un correo único, para no depender del orden de ejecución.

| ID | Escenario | Pasos | Resultado esperado | Sprint |
| --- | --- | --- | --- | --- |
| E2E-01 | Registro e inicio de sesión | 1. Registrar un usuario nuevo. 2. Cerrar sesión. 3. Iniciar sesión con el mismo correo. | Llega a `/proyectos` y ve su nombre en el menú | 2 |
| E2E-02 | Proyecto y backlog | 1. Crear un proyecto. 2. Crear 3 historias. 3. Estimarlas con 3, 5 y 8. 4. Reordenar el backlog. | Las 3 historias aparecen con sus puntos y en el nuevo orden | 2 |
| E2E-03 | Ciclo de sprint | 1. Crear un sprint. 2. Agregar historias estimadas. 3. Iniciarlo. 4. Mover una historia en el Kanban hasta Hecho. 5. Cerrar el sprint. | El sprint queda Cerrado y la historia en Hecho; las demás vuelven al backlog | 2 |
| E2E-04 | Regla de negocio | 1. Con un sprint activo, intentar iniciar un segundo sprint. | Se muestra el error de RN-01 y el segundo sprint sigue Planificado | 4 |
| E2E-05 | Asistente IA | 1. Escribir una idea en el panel IA del backlog. 2. Generar historias. 3. Aceptar una. | La historia aceptada aparece en el backlog con la etiqueta "Sugerido por IA" | 3 |
| E2E-06 | Permisos | 1. Entrar como Desarrollador a un proyecto con sprint planificado. | No ve el botón de iniciar sprint | 4 |

## Criterios de entrada y salida

**Criterios de entrada** (para empezar a probar una historia o una versión)

- La historia está en un PR con la plantilla llena y enlazada a su issue.
- El código compila y el lint pasa.
- Para E2E: la aplicación levanta con `docker compose up` y `/health` responde `Healthy`.

**Criterios de salida para fusionar un PR en `develop`**

- Los checks `backend`, `frontend` y `docker` del CI están en verde.
- Hay pruebas nuevas para la lógica agregada.
- Otro integrante aprobó el PR.

**Criterios de salida para una versión en `main`**

- Todo lo anterior, más los escenarios E2E del sprint en verde.
- Cobertura ≥ 70 % en Application y ≥ 60 % en frontend.
- Ningún bug abierto con etiqueta `prioridad:alta`.

**Gestión de fallos:** cada fallo se registra como issue con la plantilla `bug.md`, la etiqueta `tipo:bug` y la del módulo responsable.

## Responsables

| Persona | Responsabilidad |
| --- | --- |
| Albert | Pruebas unitarias, de integración y de IA del backend |
| Eliana | Pruebas unitarias y de componentes del frontend |
| Ezequiel | Plan de pruebas, pipeline de CI, pruebas de humo, suite E2E con Playwright y seguimiento de los bugs |
| Los tres | Revisar que cada PR traiga sus pruebas antes de aprobarlo |
