# ADR-003: Git Flow simplificado con ramas protegidas

- **Estado:** Aceptado
- **Fecha:** 2026-12-04
- **Autor:** Ezequiel

## Contexto

ScrumMate lo desarrollan tres personas en paralelo, cada una en su propio módulo (backend, frontend y DevOps), dentro de un solo repositorio. El proyecto se entrega por sprints de una semana y la materia (SCM I) evalúa que cada cambio sea trazable: qué se pidió, quién lo hizo, quién lo revisó y en qué versión quedó.

Necesitamos una forma de trabajar con Git que:

- Evite que el trabajo de uno rompa el de los demás.
- Deje siempre una versión estable lista para mostrar.
- Obligue a que todo cambio pase por revisión y por el pipeline de CI.
- Sea sencilla para un equipo pequeño y con poca experiencia en Git.

## Decisión

Usamos un **Git Flow simplificado** con cuatro tipos de rama:

| Rama | Para qué | Regla |
| --- | --- | --- |
| `main` | Versión entregable. Cada merge es una versión con tag (`v0.1.0`, `v0.2.0`…) | Protegida. Solo recibe PR desde `develop` o `release/*`, con CI en verde y 1 aprobación |
| `develop` | Integración del sprint | Protegida. Solo recibe PR desde ramas `feature/*` o `fix/*`, con CI en verde y 1 aprobación |
| `feature/<nombre>` | Trabajo de cada integrante o de una historia | Nace de `develop` y vuelve a `develop` por Pull Request |
| `release/<versión>` | Estabilizar una entrega al cierre del sprint | Solo correcciones. Se fusiona en `main` y en `develop` |

Cada integrante trabaja en la rama de su módulo (`feature/modulo-a-backend`, `feature/modulo-b-frontend`, `feature/modulo-c-devops`) y actualiza su rama con `develop` antes de abrir un PR.

Reglas que acompañan la decisión:

- **Commits** con Conventional Commits (`feat:`, `fix:`, `docs:`, `ci:`, `chore:`) y el ámbito del módulo.
- **Pull Requests** pequeños, enlazados a su issue con `Closes #N`, con la plantilla llena.
- **Revisión cruzada:** el PR de un módulo lo aprueba un integrante de otro módulo. `CODEOWNERS` pide la revisión automáticamente.
- **Protección de ramas** con un ruleset de GitHub sobre `main` y `develop`: PR obligatorio, 1 aprobación, checks `backend`, `frontend` y `docker` en verde, sin force push y sin borrado.
- **Versiones** con SemVer. Al cierre de cada sprint, el Scrum Master abre el PR de `develop` a `main` y crea el tag (ver `docs/11-lineas-base.md`).

## Alternativas consideradas

- **Git Flow completo** (con ramas `hotfix/*` y versiones largas): demasiadas ramas para tres personas y sprints de una semana.
- **Trunk-based development** (todos trabajan sobre `main` con ramas de horas): exige mucha disciplina y pruebas automáticas maduras desde el día uno; además, no deja una versión estable separada para la demo.
- **GitHub Flow** (solo `main` y ramas de trabajo): es simple, pero mezcla el trabajo en curso con la versión entregable y no encaja con la idea de cerrar un sprint con una versión congelada.

## Consecuencias

**Positivas**

- `main` siempre tiene una versión estable y etiquetada que se puede mostrar o desplegar.
- Cada cambio queda enlazado a un issue, un PR, una revisión y una ejecución del CI.
- Los conflictos se detectan pronto porque todos integran en `develop` con frecuencia.

**Negativas**

- Hay que actualizar la rama propia con `develop` antes de cada PR.
- Un cambio urgente necesita una aprobación, aunque sea pequeño.
- Como el repositorio está en una cuenta personal, solo el dueño (Albert) puede activar la protección de ramas; el Scrum Master depende de él para esa configuración.
