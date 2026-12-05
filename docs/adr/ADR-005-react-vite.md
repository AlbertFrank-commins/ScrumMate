# ADR-005: React + TypeScript + Vite para el frontend

- **Estado:** Aceptado
- **Fecha:** 2026-11-28
- **Autor:** Eliana

## Contexto

ScrumMate requiere una interfaz web interactiva (SPA) capaz de soportar un tablero Kanban con arrastrar y soltar (`@dnd-kit`), ordenamiento de backlog, gráficos de burndown y velocidad, consumo de respuestas en streaming (SSE) del asistente de IA local y una sincronización estricta con los contratos JSON publicados por la API REST en ASP.NET Core 8. Además, el equipo necesita avanzar en paralelo con datos simulados mientras los endpoints reales se implementan en el Módulo A.

## Decisión

Se adopta **React 18** con **TypeScript 5** y **Vite 5** como base del Módulo B (`/frontend`), complementado con:

- **Estilos:** Tailwind CSS 3 con tokens definidos para la paleta y tipografía de ScrumMate.
- **Rutas:** React Router 6 con rutas protegidas por sesión.
- **Datos y estado:** TanStack Query 5 para caché y mutaciones HTTP, Zustand para estado global ligero (sesión y proyecto activo) y Axios con tipos generados desde OpenAPI (`openapi-typescript`).
- **Formularios, DnD y gráficos:** React Hook Form + Zod, `@dnd-kit` y Recharts.
- **Pruebas y desarrollo desacoplado:** Vitest + React Testing Library + MSW (Mock Service Worker).

## Alternativas consideradas

- **Next.js:** descartado porque ScrumMate es una aplicación de gestión interna tras inicio de sesión que no requiere renderizado en servidor (SSR) ni SEO, y añadiría complejidad innecesaria en el contenedor web de `nginx:alpine`.
- **Angular:** descartado por mayor sobrecarga de boilerplate y menor agilidad para prototipar e integrar librerías ligeras como Zustand, TanStack Query y `@dnd-kit`.
- **React con JavaScript sin TypeScript:** descartado porque impide validar en tiempo de compilación los tipos generados desde `swagger.json`.

## Consecuencias

- Compilación rápida y recarga instantánea en desarrollo con Vite (`npm run dev`).
- Contrato tipado entre frontend y backend regenerable con `npm run api:tipos`.
- Desbloqueo del frontend desde el Sprint 0/1 mediante handlers de MSW mientras el backend completa cada endpoint.
- Requiere mantener actualizada la guía de estilos y sincronizar cualquier cambio de DTO o ruta mediante PRs coordinados entre los módulos A y B.
