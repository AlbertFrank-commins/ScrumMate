# RFC-C-04: Documentación del Módulo C y actas de sprint

- **Autor:** Ezequiel (Módulo C)
- **Módulos afectados:** C
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-05 y 2026-12-10
- **Commits:**
  - `0e8bf71` docs: agregar las actas de los sprints 1 y 2
  - `6732ecb` docs: explicar por qué usamos kind y GitHub Actions
  - `c37cb65` docs: escribir el plan de implementación y la guía de Kubernetes
  - `docs: acta del Sprint 3 y RFC del Módulo C` (el hash queda en el PR)

## Problema

`docs/09-plan-implementacion.md` estaba vacío, `docs/10-guia-despliegue.md` no tenía la sección de Kubernetes, ADR-006 y ADR-007 eran solo TODO y en `docs/sprints/` solo existía el acta del Sprint 0.

## Propuesta

| Documento | Contenido |
| --- | --- |
| `docs/09-plan-implementacion.md` | Entornos (local, staging, demo), pasos de despliegue, verificación y plan de rollback |
| `docs/10-guia-despliegue.md` | Sección "Kubernetes con kind": herramientas, clúster, imágenes, secreto, despliegue, verificación y problemas comunes |
| `docs/adr/ADR-006-kubernetes-kind.md` | Por qué kind + Kustomize y no Minikube, k3d o la nube |
| `docs/adr/ADR-007-github-actions.md` | Por qué GitHub Actions + GHCR y qué hace cada workflow |
| `docs/sprints/sprint-1.md` a `sprint-3.md` | Planificación, resultado y retrospectiva de cada sprint |

## Impacto en contrato de API, base de datos o prompts

- **API / Base de datos / Prompts:** Ninguno.

## Alternativas

- Documentar el despliegue solo en el README: mezclaría la guía de uso con el plan de implementación que pide la materia.

## Evidencia de pruebas

No aplica (documentación). El workflow `Docs` comprueba los enlaces de los archivos Markdown en el PR.

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [x] Ezequiel
