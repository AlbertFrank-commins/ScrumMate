# Migraciones

Se generan con:

```bash
cd backend
dotnet ef migrations add Inicial -p src/ScrumMate.Infrastructure -s src/ScrumMate.Api -o Persistence/Migrations
```

Nunca edites una migración ya fusionada en `develop`; crea una nueva.

## Historial

| Migración | Commit | Qué cambia |
| --- | --- | --- |
| `20261128035146_Inicial` | 2 | Todas las tablas, índices y checks del esquema. |
| `20261203180345_SprintPuntosAlCierre` | 9 | Columna `sprints.puntos_comprometidos_al_cierre` (entero, opcional) y su check `>= 0`. Se rellena al cerrar un sprint; los sprints cerrados antes de esta migración la tienen vacía y usan la suma de sus historias. |

En Development, la API aplica las migraciones pendientes al arrancar, así que basta con volver a ejecutarla.
