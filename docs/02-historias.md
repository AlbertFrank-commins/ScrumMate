# Historias de usuario

**Responsable:** Eliana

Este documento es el espejo del backlog del equipo. Cada historia se crea como issue con la plantilla
`.github/ISSUE_TEMPLATE/historia.md`, la etiqueta `tipo:historia` y la del módulo que la implementa.
El código `HU-XX` va al inicio del título del issue para enlazarlo con esta tabla.

**Convenciones**

- Puntos en escala Fibonacci (1, 2, 3, 5, 8, 13, 21), igual que la regla RN-04 del producto.
- Criterios en formato **Dado / Cuando / Entonces**.
- *Módulos*: **A** = backend, BD e IA · **B** = frontend y UX · **C** = DevOps y QA. Una historia que toca
  A y B se divide en un issue por módulo con el mismo código (`HU-07 [A]`, `HU-07 [B]`).
- *Sprint*: el sprint del plan del equipo en el que se entrega (ver Manual de Módulos, sección 7).

## Roles

| Rol | Quién es | Qué puede hacer |
| --- | --- | --- |
| Visitante | Persona sin sesión | Registrarse e iniciar sesión |
| Product Owner (PO) | Dueño del producto | Crear, priorizar y reordenar el backlog; gestionar miembros; generar historias y criterios con IA |
| Scrum Master (SM) | Facilitador | Crear, planificar, iniciar y cerrar sprints |
| Desarrollador | Miembro del equipo | Estimar, tomar y mover historias en el tablero |
| Miembro | Cualquiera de los tres roles anteriores | Ver todo el proyecto, usar el chat y los reportes |

## Épicas

| Código | Épica | Objetivo | Historias | Puntos | Sprint |
| --- | --- | --- | --- | --- | --- |
| EP-01 | Autenticación | Entrar a la app de forma segura con una cuenta propia | HU-01 a HU-03 | 8 | 1 |
| EP-02 | Proyectos y miembros | Organizar el trabajo por proyecto y asignar roles | HU-04 a HU-07 | 13 | 1 |
| EP-03 | Backlog | Construir y priorizar el backlog con historias estimadas | HU-08 a HU-13 | 24 | 1-2 |
| EP-04 | Sprints | Planificar y ejecutar sprints con sus reglas | HU-14 a HU-17 | 21 | 2 |
| EP-05 | Tablero Kanban | Ver y mover el trabajo del sprint activo | HU-18 a HU-19 | 11 | 2 |
| EP-06 | Asistente IA | Acelerar la escritura y estimación con un LLM local | HU-20 a HU-25 | 37 | 3 |
| EP-07 | Reportes | Medir el avance del sprint y la velocidad del equipo | HU-26 a HU-28 | 13 | 4 |
| EP-08 | Calidad y entrega | Construir, probar y desplegar igual en cualquier máquina | HU-29 a HU-31 | 21 | 0-4 |
| | **Total** | | **31 historias** | **148** | |

## Historias por épica (Como / Quiero / Para + criterios + puntos)

### EP-01 · Autenticación

#### HU-01 · Registrarme

**Como** visitante **quiero** crear una cuenta con nombre, correo y contraseña **para** empezar a usar ScrumMate.

- [ ] **Dado** que estoy en `/registro`, **cuando** envío nombre, correo válido y contraseña de al menos 8 caracteres, **entonces** se crea mi cuenta y voy a `/login`.
- [ ] **Dado** que el correo ya existe, **cuando** envío el formulario, **entonces** veo "Ya existe un usuario registrado con ese correo" (409).
- [ ] **Dado** que dejo un campo vacío o el correo es inválido, **cuando** envío, **entonces** veo el error junto al campo sin llamar a la API.

Puntos: **3** · Módulos: A, B · Sprint 1 · Pantalla: `RegistroPage`

#### HU-02 · Iniciar sesión

**Como** usuario registrado **quiero** iniciar sesión con correo y contraseña **para** acceder a mis proyectos.

- [ ] **Dado** credenciales correctas, **cuando** inicio sesión, **entonces** recibo un JWT y voy a `/proyectos`.
- [ ] **Dado** credenciales incorrectas, **cuando** inicio sesión, **entonces** veo "Correo o contraseña incorrectos" (401) y sigo en `/login`.
- [ ] **Dado** que recargo la página con sesión iniciada, **cuando** la app carga, **entonces** sigo dentro sin volver a iniciar sesión.

Puntos: **3** · Módulos: A, B · Sprint 1 · Pantalla: `LoginPage`

#### HU-03 · Proteger las rutas y cerrar sesión

**Como** usuario **quiero** que las pantallas internas exijan sesión y poder cerrarla **para** que nadie vea mis proyectos sin permiso.

- [ ] **Dado** que no tengo sesión, **cuando** abro cualquier ruta de `/proyectos`, **entonces** soy redirigido a `/login`.
- [ ] **Dado** que mi token expiró, **cuando** la API responde 401, **entonces** se cierra la sesión y voy a `/login`.
- [ ] **Dado** que tengo sesión, **cuando** pulso "Cerrar sesión", **entonces** se borra el token y vuelvo a `/login`.

Puntos: **2** · Módulos: A, B · Sprint 1 · Pantalla: `RutaProtegida`, `ProyectoLayout`

### EP-02 · Proyectos y miembros

#### HU-04 · Crear un proyecto

**Como** usuario **quiero** crear un proyecto con nombre y descripción **para** organizar el trabajo de mi equipo.

- [ ] **Dado** que estoy en `/proyectos`, **cuando** creo un proyecto con nombre, **entonces** aparece en mi lista y yo quedo como Product Owner.
- [ ] **Dado** que dejo el nombre vacío o paso de 100 caracteres, **cuando** guardo, **entonces** veo el error y no se crea.

Puntos: **3** · Módulos: A, B · Sprint 1 · Pantalla: `ProyectosPage`

#### HU-05 · Ver mis proyectos

**Como** usuario **quiero** ver solo los proyectos en los que soy miembro, con mi rol **para** entrar rápido al que necesito.

- [ ] **Dado** que pertenezco a varios proyectos, **cuando** abro `/proyectos`, **entonces** veo una tarjeta por proyecto con nombre, mi rol y número de miembros.
- [ ] **Dado** que no pertenezco a ningún proyecto, **cuando** abro `/proyectos`, **entonces** veo un estado vacío con el botón Crear.
- [ ] **Dado** que abro un proyecto, **cuando** entro, **entonces** la barra lateral muestra su nombre y las opciones según mi rol.

Puntos: **2** · Módulos: A, B · Sprint 1 · Pantalla: `ProyectosPage`, `ProyectoLayout`

#### HU-06 · Gestionar miembros y roles

**Como** Product Owner **quiero** agregar miembros por correo, cambiar su rol y quitarlos **para** formar el equipo del proyecto.

- [ ] **Dado** que soy PO, **cuando** agrego un correo registrado con un rol, **entonces** aparece en la lista de miembros.
- [ ] **Dado** que soy el único PO, **cuando** intento quitarme o cambiar mi rol, **entonces** veo el error de RN-09 y no cambia nada.
- [ ] **Dado** que no soy PO, **cuando** abro el proyecto, **entonces** no veo la opción Configuración.

Puntos: **5** · Módulos: A, B · Sprint 1 · Reglas: RN-09 · Pantalla: `ConfiguracionPage`

#### HU-07 · Editar o eliminar un proyecto

**Como** Product Owner **quiero** editar los datos del proyecto o eliminarlo **para** mantenerlo al día.

- [ ] **Dado** que soy PO, **cuando** cambio nombre o descripción, **entonces** se guardan y se ven en la barra lateral.
- [ ] **Dado** que soy PO, **cuando** elimino el proyecto y confirmo, **entonces** desaparece de mi lista.

Puntos: **3** · Módulos: A, B · Sprint 1 · Pantalla: `ConfiguracionPage`

### EP-03 · Backlog

#### HU-08 · Crear historias de usuario

**Como** Product Owner **quiero** crear historias con título, descripción, prioridad y épica **para** construir el backlog.

- [ ] **Dado** que soy PO, **cuando** creo una historia válida, **entonces** aparece al final del backlog en estado Por hacer.
- [ ] **Dado** que no soy PO, **cuando** abro el backlog, **entonces** no veo el botón "Nueva historia" y la API respondería 403 (RN-02).
- [ ] **Dado** que el título está vacío o pasa de 200 caracteres, **cuando** guardo, **entonces** veo el error.

Puntos: **3** · Módulos: A, B · Sprint 1 · Reglas: RN-02 · Pantalla: `BacklogPage`

#### HU-09 · Agrupar el backlog por épicas

**Como** Product Owner **quiero** crear épicas con color y filtrar el backlog por épica **para** ver el trabajo por tema.

- [ ] **Dado** que hay épicas, **cuando** pulso una épica en los filtros, **entonces** solo veo sus historias.
- [ ] **Dado** que una historia tiene épica, **cuando** la veo en el backlog, **entonces** muestra una etiqueta con el color de la épica.

Puntos: **3** · Módulos: A, B · Sprint 1 · Pantalla: `BacklogPage`

#### HU-10 · Priorizar el backlog arrastrando

**Como** Product Owner **quiero** reordenar el backlog arrastrando las historias **para** dejar arriba lo más valioso.

- [ ] **Dado** que soy PO, **cuando** arrastro una historia a otra posición, **entonces** el nuevo orden se guarda y se mantiene al recargar.
- [ ] **Dado** que no soy PO, **cuando** intento arrastrar, **entonces** no puedo reordenar (RN-02).

Puntos: **5** · Módulos: A, B · Sprint 1 · Reglas: RN-02 · Pantalla: `BacklogPage` (`ListaBacklog`)

#### HU-11 · Estimar una historia

**Como** miembro del equipo **quiero** asignar puntos a una historia **para** saber cuánto esfuerzo implica.

- [ ] **Dado** que abro el detalle de una historia, **cuando** elijo un valor del selector, **entonces** se guarda y se ve en el backlog.
- [ ] **Dado** que se envía un valor fuera de 1, 2, 3, 5, 8, 13, 21, **cuando** la API lo recibe, **entonces** responde 409 (RN-04).

Puntos: **3** · Módulos: A, B · Sprint 1 · Reglas: RN-04 · Pantalla: `HistoriaDetallePage` (`SelectorPuntos`)

#### HU-12 · Escribir criterios de aceptación

**Como** Product Owner **quiero** agregar criterios Dado / Cuando / Entonces y que el equipo los marque como cumplidos **para** saber cuándo una historia está terminada.

- [ ] **Dado** que completo los tres campos, **cuando** agrego el criterio, **entonces** aparece en la lista sin marcar.
- [ ] **Dado** que falta un campo, **cuando** agrego, **entonces** veo "Los tres campos son obligatorios".
- [ ] **Dado** un criterio, **cuando** marco su casilla, **entonces** queda como cumplido.

Puntos: **5** · Módulos: A, B · Sprint 2 · Reglas: RN-07 · Pantalla: `HistoriaDetallePage` (`EditorCriterios`)

#### HU-13 · Ver el detalle y asignar una historia

**Como** desarrollador **quiero** ver el detalle de una historia y asignármela **para** saber qué hacer y que el equipo sepa quién la lleva.

- [ ] **Dado** que pulso una historia en el backlog o el tablero, **cuando** se abre el detalle, **entonces** veo descripción, prioridad, estado, puntos, criterios y responsable.
- [ ] **Dado** que elijo un miembro en "Responsable", **cuando** guardo, **entonces** sus iniciales aparecen en la tarjeta.

Puntos: **5** · Módulos: A, B · Sprint 2 · Pantalla: `HistoriaDetallePage`

### EP-04 · Sprints

#### HU-14 · Crear un sprint

**Como** Scrum Master **quiero** crear un sprint con nombre, meta y fechas **para** planificar la siguiente iteración.

- [ ] **Dado** que soy SM, **cuando** creo un sprint de 1 a 4 semanas, **entonces** aparece en "Planificados".
- [ ] **Dado** que la fecha de fin no es posterior a la de inicio o la duración no está entre 1 y 4 semanas, **cuando** guardo, **entonces** veo el error de RN-08.
- [ ] **Dado** que no soy SM, **cuando** abro Sprints, **entonces** no veo "Nuevo sprint" (RN-03).

Puntos: **3** · Módulos: A, B · Sprint 2 · Reglas: RN-03, RN-08 · Pantalla: `SprintsPage`

#### HU-15 · Planificar el sprint

**Como** Scrum Master **quiero** mover historias del backlog al sprint viendo los puntos comprometidos **para** no comprometer más de lo que el equipo puede hacer.

- [ ] **Dado** una historia estimada, **cuando** la agrego al sprint, **entonces** pasa a la columna del sprint y suma sus puntos.
- [ ] **Dado** una historia sin puntos, **cuando** intento agregarla, **entonces** el botón está deshabilitado y la API respondería 409 (RN-05).
- [ ] **Dado** una historia del sprint, **cuando** la quito, **entonces** vuelve al backlog y se restan sus puntos.

Puntos: **8** · Módulos: A, B · Sprint 2 · Reglas: RN-05 · Pantalla: `PlanificarSprintPage`

#### HU-16 · Iniciar un sprint

**Como** Scrum Master **quiero** iniciar un sprint planificado **para** que el equipo empiece a trabajar en él.

- [ ] **Dado** que no hay sprint activo, **cuando** inicio un sprint planificado, **entonces** pasa a "Sprint activo" y se ve en el tablero.
- [ ] **Dado** que ya hay un sprint activo, **cuando** intento iniciar otro, **entonces** veo el error de RN-01 (escenario E2E-04).
- [ ] **Dado** que soy Desarrollador, **cuando** abro Sprints, **entonces** no veo el botón Iniciar (escenario E2E-06).

Puntos: **5** · Módulos: A, B · Sprint 2 · Reglas: RN-01, RN-03 · Pantalla: `SprintsPage`

#### HU-17 · Cerrar un sprint

**Como** Scrum Master **quiero** cerrar el sprint activo **para** terminar la iteración y devolver lo pendiente al backlog.

- [ ] **Dado** que ninguna historia está En revisión, **cuando** cierro el sprint y confirmo, **entonces** pasa a "Cerrados" y las historias Por hacer y En progreso vuelven al backlog.
- [ ] **Dado** que hay historias En revisión, **cuando** intento cerrar, **entonces** veo el error de RN-06 y el sprint sigue activo.

Puntos: **5** · Módulos: A, B · Sprint 2 · Reglas: RN-03, RN-06 · Pantalla: `TableroPage`

### EP-05 · Tablero Kanban

#### HU-18 · Ver el tablero del sprint activo

**Como** miembro del equipo **quiero** ver las historias del sprint activo en cuatro columnas **para** saber en qué estado está cada una.

- [ ] **Dado** que hay un sprint activo, **cuando** abro el tablero, **entonces** veo Por hacer, En progreso, En revisión y Hecho, cada una con contador y puntos.
- [ ] **Dado** que no hay sprint activo, **cuando** abro el tablero, **entonces** veo un estado vacío con enlace a Sprints.
- [ ] **Dado** una pantalla menor a 1024 px, **cuando** abro el tablero, **entonces** las columnas se desplazan en horizontal.

Puntos: **3** · Módulos: A, B · Sprint 2 · Pantalla: `TableroPage` (`TableroKanban`)

#### HU-19 · Mover historias en el tablero

**Como** desarrollador **quiero** arrastrar una tarjeta de una columna a otra **para** actualizar su estado sin abrir formularios.

- [ ] **Dado** una historia, **cuando** la arrastro a otra columna, **entonces** cambia de columna al instante y se guarda el nuevo estado en el historial.
- [ ] **Dado** una historia que no está En revisión o con criterios sin cumplir, **cuando** la muevo a Hecho, **entonces** vuelve a su columna y veo el error de RN-07.
- [ ] **Dado** que muevo una historia a Hecho, **cuando** se guarda, **entonces** suben los puntos completados del sprint.

Puntos: **8** · Módulos: A, B · Sprint 2 · Reglas: RN-07 · Pantalla: `TableroPage` (`TableroKanban`)

### EP-06 · Asistente IA

Todo lo que genera la IA se muestra con la etiqueta **"Sugerido por IA"** y no se guarda hasta que el usuario pulsa **Aceptar** (RN-10).
La IA corre en local con Ollama (`qwen2.5:3b`).

#### HU-20 · Generar historias desde una idea

**Como** Product Owner **quiero** escribir una idea y recibir de 3 a 6 historias sugeridas **para** armar el backlog más rápido.

- [ ] **Dado** que escribo una idea, **cuando** pulso "Generar historias", **entonces** veo las sugerencias con título, "Como / Quiero / Para" y prioridad.
- [ ] **Dado** las sugerencias, **cuando** edito una, descarto otra y pulso Aceptar, **entonces** solo las que quedaron se agregan al backlog con mis cambios.
- [ ] **Dado** que descarto todas, **cuando** vuelvo al backlog, **entonces** no se agregó ninguna historia (RN-10, escenario E2E-05).

Puntos: **8** · Módulos: A, B · Sprint 3 · Reglas: RN-02, RN-10 · Pantalla: `BacklogPage` (`PanelIaHistorias`)

#### HU-21 · Sugerir criterios de aceptación

**Como** Product Owner **quiero** que la IA proponga criterios Dado / Cuando / Entonces para una historia **para** no olvidar casos importantes.

- [ ] **Dado** una historia, **cuando** pulso "Sugerir criterios con IA", **entonces** veo los criterios sugeridos marcados como "Sugerido por IA".
- [ ] **Dado** los criterios sugeridos, **cuando** pulso Aceptar, **entonces** se agregan a la historia sin marcar; **cuando** pulso Descartar, **entonces** no cambia nada.

Puntos: **5** · Módulos: A, B · Sprint 3 · Reglas: RN-10 · Pantalla: `HistoriaDetallePage` (`BotonSugerirIa`)

#### HU-22 · Sugerir una estimación

**Como** miembro del equipo **quiero** que la IA proponga puntos con una justificación **para** tener una referencia al estimar.

- [ ] **Dado** una historia, **cuando** pido la estimación, **entonces** veo un valor Fibonacci y la justificación.
- [ ] **Dado** la estimación sugerida, **cuando** pulso Aceptar, **entonces** se guardan esos puntos en la historia.

Puntos: **3** · Módulos: A, B · Sprint 3 · Reglas: RN-04, RN-10 · Pantalla: `HistoriaDetallePage` (`BotonSugerirIa`)

#### HU-23 · Resumir el sprint

**Como** miembro del equipo **quiero** un resumen del sprint con avance, bloqueos, riesgos y una recomendación **para** preparar el daily y la revisión.

- [ ] **Dado** un sprint activo o cerrado, **cuando** pulso "Generar resumen", **entonces** veo avance, bloqueos, riesgos y recomendación.
- [ ] **Dado** un resumen ya generado, **cuando** pulso "Regenerar", **entonces** se pide uno nuevo.

Puntos: **5** · Módulos: A, B · Sprint 3 · Pantalla: `TableroPage`, `ReportesPage` (`ResumenSprintIa`)

#### HU-24 · Conversar con el asistente del proyecto

**Como** miembro del equipo **quiero** hacer preguntas sobre el proyecto en un chat **para** obtener respuestas sin revisar cada pantalla.

- [ ] **Dado** que escribo una pregunta o elijo una sugerida, **cuando** la envío, **entonces** la respuesta aparece a medida que se genera (streaming SSE).
- [ ] **Dado** que la respuesta tarda, **cuando** pulso Detener, **entonces** se corta la respuesta.
- [ ] **Dado** que el modelo falla, **cuando** envío la pregunta, **entonces** veo un mensaje de error y puedo volver a preguntar.

Puntos: **8** · Módulos: A, B · Sprint 3 · Pantalla: `AsistentePage` (`ChatAsistente`)

#### HU-25 · Validar y registrar las respuestas de la IA

**Como** equipo **queremos** que cada respuesta del modelo se valide y quede registrada **para** no guardar datos mal formados y poder medir su uso.

- [ ] **Dado** que el modelo devuelve JSON inválido, **cuando** la API lo valida, **entonces** reintenta una vez con un mensaje de corrección.
- [ ] **Dado** cualquier sugerencia, **cuando** se genera, **entonces** se guarda en `sugerencias_ia` con tipo, modelo, duración y si fue aceptada.

Puntos: **8** · Módulos: A · Sprint 3 · Reglas: RN-10

### EP-07 · Reportes

#### HU-26 · Ver el burndown del sprint

**Como** Scrum Master **quiero** ver el burndown real contra el ideal **para** saber si el sprint va a tiempo.

- [ ] **Dado** un sprint iniciado, **cuando** abro Reportes, **entonces** veo la línea ideal y la real de puntos restantes por día.
- [ ] **Dado** varios sprints iniciados, **cuando** elijo otro en el selector, **entonces** el gráfico cambia a ese sprint.

Puntos: **5** · Módulos: A, B · Sprint 4 · Pantalla: `ReportesPage` (`GraficoBurndown`)

#### HU-27 · Ver la velocidad del equipo

**Como** Product Owner **quiero** ver los puntos comprometidos y completados de cada sprint **para** planificar con datos reales.

- [ ] **Dado** sprints iniciados, **cuando** abro Reportes, **entonces** veo barras de comprometidos y completados por sprint.
- [ ] **Dado** sprints cerrados, **cuando** abro Reportes, **entonces** veo la velocidad promedio.

Puntos: **5** · Módulos: A, B · Sprint 4 · Pantalla: `ReportesPage` (`GraficoVelocidad`)

#### HU-28 · Ver historias por estado

**Como** miembro del equipo **quiero** ver cuántas historias y puntos hay en cada estado **para** detectar cuellos de botella.

- [ ] **Dado** un sprint activo, **cuando** abro Reportes, **entonces** veo el número de historias y puntos de cada columna del Kanban.
- [ ] **Dado** que no hay sprints iniciados, **cuando** abro Reportes, **entonces** veo un estado vacío.

Puntos: **3** · Módulos: A, B · Sprint 4 · Pantalla: `ReportesPage`

### EP-08 · Calidad y entrega

#### HU-29 · Levantar todo con un comando

**Como** desarrollador del equipo **quiero** levantar la base de datos, Ollama, la API y la web con Docker Compose **para** trabajar igual en cualquier máquina.

- [ ] **Dado** un clon limpio, **cuando** ejecuto `cp .env.example .env && docker compose up -d`, **entonces** la app responde en `http://localhost:5173`.
- [ ] **Dado** el primer arranque, **cuando** se levanta Compose, **entonces** se descarga el modelo `qwen2.5:3b` una sola vez.

Puntos: **5** · Módulos: C · Sprint 1

#### HU-30 · Integración continua en cada PR

**Como** equipo **queremos** que cada PR compile, pase lint y pruebas **para** no romper `develop`.

- [ ] **Dado** un PR hacia `develop` o `main`, **cuando** se abre, **entonces** corren los jobs de backend, frontend y docker.
- [ ] **Dado** un job en rojo, **cuando** se intenta fusionar, **entonces** GitHub lo bloquea.

Puntos: **8** · Módulos: C · Sprint 0-1

#### HU-31 · Desplegar la demo en Kubernetes y probarla de extremo a extremo

**Como** equipo **queremos** desplegar la versión etiquetada en kind y correr Playwright **para** demostrar que todo funciona junto.

- [ ] **Dado** un tag `vX.Y.Z` en `main`, **cuando** corre `release.yml`, **entonces** se publican las imágenes y se despliega el overlay demo.
- [ ] **Dado** el despliegue, **cuando** corre la suite E2E-01 a E2E-06, **entonces** todos los escenarios pasan.

Puntos: **8** · Módulos: C · Sprint 3-4

## Trazabilidad con reglas de negocio

| Regla | Historias |
| --- | --- |
| RN-01 Un solo sprint activo | HU-16 |
| RN-02 Solo el PO gestiona el backlog | HU-08, HU-10, HU-20 |
| RN-03 Solo el SM inicia y cierra sprints | HU-14, HU-16, HU-17 |
| RN-04 Puntos Fibonacci | HU-11, HU-22 |
| RN-05 Sin puntos no entra al sprint | HU-15 |
| RN-06 No cerrar con historias En revisión | HU-17 |
| RN-07 A Hecho solo desde En revisión y con criterios cumplidos | HU-12, HU-19 |
| RN-08 Duración del sprint de 1 a 4 semanas | HU-14 |
| RN-09 Siempre al menos un PO | HU-06 |
| RN-10 La IA solo sugiere | HU-20 a HU-22, HU-25 |
