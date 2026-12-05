# ADR-006: Kubernetes local con kind

- **Estado:** Aceptado
- **Fecha:** 2026-12-05
- **Autor:** Ezequiel

## Contexto

La propuesta del proyecto pide desplegar ScrumMate en Kubernetes para la entrega final. El equipo no tiene presupuesto para un clúster en la nube y la demo debe funcionar sin internet (por eso la IA corre en local con Ollama). Además, el pipeline de CD necesita un clúster desechable donde probar cada versión antes de mostrarla.

## Decisión

Usamos **kind** (Kubernetes in Docker) como clúster, tanto en las computadoras del equipo como dentro de GitHub Actions.

- Los manifiestos viven en `k8s/` y se organizan con **Kustomize**: una base común (`k8s/base`) y dos overlays (`staging` y `demo`) que solo cambian la etiqueta de las imágenes y el número de réplicas.
- La base define: namespace `scrummate`, ConfigMap, PostgreSQL como StatefulSet con volumen, Ollama con su volumen de modelos, la API y la web como Deployments, un Ingress con ingress-nginx y dos Jobs:
  - `migraciones`: aplica las migraciones de EF Core con un bundle antes de actualizar la API.
  - `ollama-modelo`: descarga el modelo `qwen2.5:3b` en el volumen de Ollama.
- Los secretos (clave de PostgreSQL, cadena de conexión y clave JWT) no se suben al repositorio: se crean con `kubectl create secret` a partir de `k8s/base/secret.example.yaml`.
- Las imágenes se toman de GHCR. En el pipeline se descargan y se cargan en kind con `kind load docker-image`.

## Alternativas consideradas

- **Minikube:** necesita una máquina virtual o un driver adicional y consume más recursos; kind corre sobre el mismo Docker que ya usamos.
- **k3d / k3s:** muy liviano, pero el equipo no lo conoce y tiene menos ejemplos en GitHub Actions.
- **Docker Desktop con Kubernetes activado:** solo funciona en las computadoras con Docker Desktop y no sirve dentro de GitHub Actions.
- **Clúster en la nube (AKS, GKE, EKS):** tiene costo y depende de internet para la demo.

## Consecuencias

**Positivas**

- El mismo clúster y los mismos manifiestos sirven en local y en el pipeline.
- Crear y borrar un clúster tarda menos de dos minutos.
- Kustomize evita duplicar manifiestos entre staging y demo.

**Negativas**

- kind no es un entorno de producción: no tiene alta disponibilidad real ni balanceador externo.
- El modelo de IA pesa unos 2 GB; la primera descarga es lenta y necesita al menos 4 GB de RAM libres para Ollama.
- Los Jobs no se pueden modificar: el pipeline los borra antes de cada despliegue.
