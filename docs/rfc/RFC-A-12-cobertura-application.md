# RFC-A-12: Cobertura mínima del 70 % en Application y resultados de pruebas en CI

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, C
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-10
- **Commits:** `test(api): cobertura de Application por encima del 70 %` (el hash queda en el PR)

## Problema

La capa `ScrumMate.Application` (casos de uso, validadores y pipeline de MediatR) tenía **59,4 %** de líneas cubiertas por las pruebas unitarias. Quedaban sin probar 30 archivos: la mitad de los handlers de backlog, sprints, proyectos e IA, los validadores y los dos *behaviors* de validación. Además, CI publica el reporte de cobertura pero nada falla si la cobertura baja, y los resultados de cada prueba (TRX) no se guardan.

## Propuesta

### 1. Pruebas nuevas (este PR)

| Archivo | Pruebas | Qué cubre |
| --- | --- | --- |
| `Application/Comun/ValidadoresTests.cs` | 13 | Reglas de entrada de 15 comandos (títulos, Gherkin, color `#RRGGBB`, roles, idea de 10+ caracteres, ids vacíos). |
| `Application/Comun/PipelineTests.cs` | 5 | MediatR tal como lo registra `AddApplication`: un comando inválido no llega al handler; el chat (streaming) se valida antes de llamar al modelo y devuelve los fragmentos en orden. |
| `Application/Backlog/EpicasYEdicionTests.cs` | 9 | Épicas, editar historia, criterios, eliminar (409 si está en un sprint), backlog. |
| `Application/Sprints/QuitarCerrarListarTests.cs` | 5 | Quitar historia, cerrar (RN-06), listar, sprint inexistente. |
| `Application/Proyectos/RolesYDetalleTests.cs` | 7 | Cambiar rol, detalle del proyecto, marcar criterio, usuario actual. |
| `Application/Ia/IaHandlersTests.cs` | 11 | Permisos de cada handler de IA, rechazar sugerencia (RN-10), estado de Ollama. |

Total: **50 pruebas nuevas** (175 → 225), sin cambios en el código de producción.

### 2. Comprobación del mínimo (este PR)

- `backend/scripts/verificar_cobertura.py`: lee todos los `coverage.cobertura.xml` de una carpeta, une las líneas cubiertas y falla (código 1) si un proyecto queda por debajo del mínimo.
- `make cobertura`: ejecuta las pruebas con cobertura y comprueba `ScrumMate.Application ≥ 70 %`.

### 3. Propuesta para CI (Módulo C, la aplica Ezequiel)

`ci.yml` ya genera y publica el reporte HTML de cobertura. Se propone añadir al job `backend`:

```yaml
      - run: dotnet test backend/ScrumMate.sln --no-build -c Release --collect:"XPlat Code Coverage" --results-directory TestResults --logger "trx;LogFilePrefix=resultados"
      # ... pasos actuales de ReportGenerator ...
      - name: Comprobar cobertura mínima (RFC-A-12)
        run: python3 backend/scripts/verificar_cobertura.py TestResults --minimo ScrumMate.Application=70
      - name: Publicar resultados de pruebas (TRX)
        if: always()
        uses: actions/upload-artifact@v4
        with:
          name: resultados-pruebas-backend
          path: TestResults/**/*.trx
          retention-days: 30
```

- `--logger "trx;LogFilePrefix=resultados"` guarda un TRX por proyecto de pruebas, sin que uno pise al otro.
- El paso de cobertura hace que el PR quede en rojo si Application baja del 70 %.
- El artefacto `resultados-pruebas-backend` sirve como evidencia descargable para el log de pruebas.

## Impacto en contrato de API, base de datos o prompts

- **API, base de datos y prompts:** sin cambios.
- **CI:** ninguno hasta que el Módulo C aplique la propuesta del punto 3. El job actual ya ejecuta las 50 pruebas nuevas (≈1 s más).

## Alternativas

- `coverlet.msbuild` con `/p:Threshold=70`: obliga a cambiar el paquete de cobertura en los dos proyectos de prueba y mide cada proyecto por separado (no suma unitarias + integración).
- Medir solo con las pruebas de integración: sube el número pero no prueba los casos de error de cada handler.
- Un umbral global de toda la solución: Infrastructure incluye migraciones generadas y bajaría el promedio sin aportar información.

## Evidencia de pruebas

Ejecutado el 2026-12-10 (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 225 | 225 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

**Cobertura de líneas (salida de `verificar_cobertura.py`):**

| Proyecto | Antes (unitarias) | Ahora (unitarias) | Ahora (unitarias + integración) |
| --- | --- | --- | --- |
| ScrumMate.Application | 59,4 % | **88,9 %** | **95,9 %** |
| ScrumMate.Domain | 88,6 % | 88,8 % | 89,0 % |
| ScrumMate.Infrastructure | 11,0 % | 11,0 % | 80,3 % |
| ScrumMate.Api | n/d | n/d | 72,9 % |

**Verificación manual:** con `--minimo ScrumMate.Application=95` sobre solo las unitarias el script devuelve código 1 (comprobado que falla cuando debe). `dotnet format --verify-no-changes` sin cambios.

**Defectos encontrados:** ninguno en el código de producción.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
