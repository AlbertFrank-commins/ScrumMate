# Atajos (en Windows: usar Git Bash o ejecutar los comandos a mano)
.PHONY: up down logs test test-api test-web cobertura build deploy-demo

up:
	docker compose up -d

down:
	docker compose down

logs:
	docker compose logs -f api

test: test-api test-web

test-api:
	dotnet test backend/ScrumMate.sln

# Cobertura del backend; falla si Application baja del 70 % (RFC-A-12)
cobertura:
	rm -rf TestResults
	dotnet test backend/ScrumMate.sln --collect:"XPlat Code Coverage" --results-directory TestResults
	python3 backend/scripts/verificar_cobertura.py TestResults --minimo ScrumMate.Application=70

test-web:
	cd frontend && npm test

build:
	docker compose build

deploy-demo:
	kubectl apply -k k8s/overlays/demo
