import { http, HttpResponse } from 'msw'
import type {
  Criterio,
  CriterioSugerido,
  Epica,
  EstadoHistoria,
  Historia,
  HistoriaSugerida,
  Miembro,
  ProyectoDetalle,
  RolProyecto,
  Sprint,
  Tablero,
  Burndown,
  Velocidad,
} from '../api/tipos'

const usuarioDemo = {
  id: 'u-1',
  nombre: 'Eliana Montero',
  email: 'eliana@scrummate.local',
}

interface ProyectoMock {
  id: string
  nombre: string
  descripcion?: string
  miembros: Miembro[]
}

const proyectosIniciales = (): ProyectoMock[] => [
  {
    id: '1',
    nombre: 'ScrumMate',
    descripcion: 'Proyecto demo',
    miembros: [
      {
        usuarioId: 'u-1',
        nombre: 'Eliana Montero',
        email: 'eliana@scrummate.local',
        rol: 'ProductOwner',
      },
      {
        usuarioId: 'u-2',
        nombre: 'Albert García',
        email: 'albert@scrummate.local',
        rol: 'Desarrollador',
      },
      {
        usuarioId: 'u-3',
        nombre: 'Ezequiel Pérez',
        email: 'ezequiel@scrummate.local',
        rol: 'ScrumMaster',
      },
    ],
  },
]

let proyectosDb: ProyectoMock[] = proyectosIniciales()

// ---- Backlog mock data ----
type EpicaMock = Epica
type HistoriaMock = Historia
interface CriterioMock extends Criterio { historiaId: string }

const epicasIniciales = (): EpicaMock[] => [
  { id: 'e-1', titulo: 'Autenticación', color: '#4F46E5' },
  { id: 'e-2', titulo: 'Backlog', color: '#D97706' },
]
const historiasIniciales = (): HistoriaMock[] => [
  { id: 'h-1', titulo: 'Iniciar sesión', descripcion: 'Como usuario quiero iniciar sesión', prioridad: 'Alta', estado: 'PorHacer', ordenBacklog: 0, epicaId: 'e-1', puntos: 3 },
  { id: 'h-2', titulo: 'Crear historia', descripcion: 'Como PO quiero crear historias', prioridad: 'Media', estado: 'PorHacer', ordenBacklog: 1, epicaId: 'e-2', puntos: null, sprintId: null, asignadoAId: null },
  { id: 'h-3', titulo: 'Tablero Kanban', descripcion: 'Como equipo quiero ver el sprint en columnas', prioridad: 'Alta', estado: 'EnProgreso', ordenBacklog: 2, epicaId: 'e-2', puntos: 5, sprintId: 's-1', asignadoAId: 'u-2' },
  { id: 'h-4', titulo: 'Registrar usuario', descripcion: 'Como visitante quiero crear una cuenta', prioridad: 'Media', estado: 'EnRevision', ordenBacklog: 3, epicaId: 'e-1', puntos: 2, sprintId: 's-1' },
]
const criteriosIniciales = (): CriterioMock[] => [
  { id: 'c-1', historiaId: 'h-1', dado: 'que tengo credenciales', cuando: 'inicio sesión', entonces: 'accedo al sistema', cumplido: false },
  { id: 'c-2', historiaId: 'h-4', dado: 'un correo nuevo', cuando: 'me registro', entonces: 'se crea mi cuenta', cumplido: true },
]

let epicasDb: EpicaMock[] = epicasIniciales()
let historiasDb: HistoriaMock[] = historiasIniciales()
let criteriosDb: CriterioMock[] = criteriosIniciales()

// ---- Sprints mock data ----
type SprintMock = Omit<Sprint, 'puntosComprometidos' | 'puntosCompletados'>

const sprintsIniciales = (): SprintMock[] => [
  { id: 's-0', nombre: 'Sprint 0', meta: 'Fundación del proyecto', fechaInicio: '2026-11-02', fechaFin: '2026-11-09', estado: 'Cerrado' },
  { id: 's-1', nombre: 'Sprint 1', meta: 'Núcleo: login y backlog', fechaInicio: '2026-11-23', fechaFin: '2026-11-30', estado: 'Activo' },
  { id: 's-2', nombre: 'Sprint 2', meta: 'Scrum: sprints y Kanban', fechaInicio: '2026-11-30', fechaFin: '2026-12-07', estado: 'Planificado' },
]

let sprintsDb: SprintMock[] = sprintsIniciales()

export function resetBacklogData() {
  epicasDb = epicasIniciales()
  historiasDb = historiasIniciales()
  criteriosDb = criteriosIniciales()
  sprintsDb = sprintsIniciales()
  sugerenciasDb = new Map()
}

// ---- IA mock data (simula sugerencias_ia: se guardan solo al aceptar, RN-10) ----
type SugerenciaMock =
  | { tipo: 'Historias'; salida: { historias: HistoriaSugerida[] } }
  | { tipo: 'Criterios'; historiaId: string; salida: { criterios: CriterioSugerido[] } }
  | { tipo: 'Estimacion'; historiaId: string; salida: { puntos: number; justificacion: string } }

let sugerenciasDb = new Map<string, SugerenciaMock>()
let siguienteSugerencia = 1

function registrarSugerencia(s: SugerenciaMock): string {
  const id = `ia-${siguienteSugerencia++}`
  sugerenciasDb.set(id, s)
  return id
}

/** Los sprints cerrados del mock ya no tienen historias: su velocidad se fija aquí. */
const velocidadHistorica: Record<string, { comprometidos: number; completados: number }> = {
  's-0': { comprometidos: 10, completados: 8 },
}

const respuestaChatDemo = ['El sprint activo ', 'tiene 7 puntos comprometidos ', 'y 1 historia en revisión.']

const ESTADOS_KANBAN: EstadoHistoria[] = ['PorHacer', 'EnProgreso', 'EnRevision', 'Hecho']
const MS_DIA = 24 * 60 * 60 * 1000

function sumarPuntos(historias: Historia[]): number {
  return historias.reduce((s, h) => s + (h.puntos ?? 0), 0)
}

function aSprint(s: SprintMock): Sprint {
  const historias = historiasDb.filter((h) => h.sprintId === s.id)
  return {
    ...s,
    puntosComprometidos: sumarPuntos(historias),
    puntosCompletados: sumarPuntos(historias.filter((h) => h.estado === 'Hecho')),
  }
}

function conflicto(title: string) {
  return HttpResponse.json(
    { type: 'https://scrummate.local/errores/regla-negocio', title, status: 409 },
    { status: 409 },
  )
}

function noEncontrado(title = 'No encontrado') {
  return HttpResponse.json({ title, status: 404 }, { status: 404 })
}

export function resetMockData() {
  proyectosDb = proyectosIniciales()
}

/** API simulada mientras el endpoint real no exista (Módulo A lo marca como listo en el issue). */
export const handlers = [
  http.post('/api/v1/auth/login', async ({ request }) => {
    const cuerpo = (await request.json()) as { email?: string; password?: string }
    if (cuerpo.email === 'error@scrummate.local' || cuerpo.password === 'incorrecta') {
      return HttpResponse.json(
        {
          type: 'https://scrummate.local/errores/no-autorizado',
          title: 'Credenciales inválidas',
          status: 401,
          detail: 'Correo o contraseña incorrectos.',
        },
        { status: 401 },
      )
    }
    return HttpResponse.json({
      token: 'jwt-demo-token',
      usuario: {
        ...usuarioDemo,
        email: cuerpo.email || usuarioDemo.email,
      },
    })
  }),

  http.post('/api/v1/auth/registro', async ({ request }) => {
    const cuerpo = (await request.json()) as { nombre?: string; email?: string }
    if (cuerpo.email === 'duplicado@scrummate.local') {
      return HttpResponse.json(
        {
          type: 'https://scrummate.local/errores/conflicto',
          title: 'Correo ya registrado',
          status: 409,
          detail: 'Ya existe un usuario registrado con ese correo.',
        },
        { status: 409 },
      )
    }
    return HttpResponse.json(
      {
        id: 'u-nuevo',
        nombre: cuerpo.nombre ?? 'Usuario Nuevo',
        email: cuerpo.email ?? 'nuevo@scrummate.local',
      },
      { status: 201 },
    )
  }),

  http.get('/api/v1/auth/yo', ({ request }) => {
    const auth = request.headers.get('Authorization')
    if (!auth) {
      return HttpResponse.json(
        {
          type: 'https://scrummate.local/errores/no-autorizado',
          title: 'Sesión expirada',
          status: 401,
          detail: 'Debes iniciar sesión.',
        },
        { status: 401 },
      )
    }
    return HttpResponse.json(usuarioDemo)
  }),

  http.get('/api/v1/proyectos', () =>
    HttpResponse.json(
      proyectosDb.map((p) => ({
        id: p.id,
        nombre: p.nombre,
        descripcion: p.descripcion,
        miRol: p.miembros[0]?.rol ?? 'ProductOwner',
        cantidadMiembros: p.miembros.length,
      })),
    ),
  ),

  http.post('/api/v1/proyectos', async ({ request }) => {
    const cuerpo = (await request.json()) as { nombre: string; descripcion?: string }
    const nuevoId = String(proyectosDb.length + 1)
    proyectosDb.push({
      id: nuevoId,
      nombre: cuerpo.nombre,
      descripcion: cuerpo.descripcion,
      miembros: [
        {
          usuarioId: usuarioDemo.id,
          nombre: usuarioDemo.nombre,
          email: usuarioDemo.email,
          rol: 'ProductOwner',
        },
      ],
    })
    return HttpResponse.json({ id: nuevoId }, { status: 201 })
  }),

  http.get('/api/v1/proyectos/:id', ({ params }) => {
    const proyecto = proyectosDb.find((p) => p.id === params.id)
    if (!proyecto) {
      return HttpResponse.json(
        {
          type: 'https://scrummate.local/errores/no-encontrado',
          title: 'Proyecto no encontrado',
          status: 404,
        },
        { status: 404 },
      )
    }
    const detalle: ProyectoDetalle = {
      id: proyecto.id,
      nombre: proyecto.nombre,
      descripcion: proyecto.descripcion,
      miembros: proyecto.miembros,
    }
    return HttpResponse.json(detalle)
  }),

  http.put('/api/v1/proyectos/:id', async ({ params, request }) => {
    const proyecto = proyectosDb.find((p) => p.id === params.id)
    if (!proyecto) {
      return HttpResponse.json({ title: 'Proyecto no encontrado', status: 404 }, { status: 404 })
    }
    const cuerpo = (await request.json()) as { nombre: string; descripcion?: string }
    proyecto.nombre = cuerpo.nombre
    proyecto.descripcion = cuerpo.descripcion
    return new HttpResponse(null, { status: 204 })
  }),

  http.delete('/api/v1/proyectos/:id', ({ params }) => {
    proyectosDb = proyectosDb.filter((p) => p.id !== params.id)
    return new HttpResponse(null, { status: 204 })
  }),

  http.post('/api/v1/proyectos/:id/miembros', async ({ params, request }) => {
    const proyecto = proyectosDb.find((p) => p.id === params.id)
    if (!proyecto) {
      return HttpResponse.json({ title: 'Proyecto no encontrado', status: 404 }, { status: 404 })
    }
    const cuerpo = (await request.json()) as { email: string; rol: RolProyecto }
    const nuevoId = `u-${proyecto.miembros.length + 1}`
    proyecto.miembros.push({
      usuarioId: nuevoId,
      nombre: cuerpo.email.split('@')[0],
      email: cuerpo.email,
      rol: cuerpo.rol,
    })
    return new HttpResponse(null, { status: 204 })
  }),

  http.put('/api/v1/proyectos/:id/miembros/:usuarioId', async ({ params, request }) => {
    const proyecto = proyectosDb.find((p) => p.id === params.id)
    const miembro = proyecto?.miembros.find((m) => m.usuarioId === params.usuarioId)
    if (!proyecto || !miembro) {
      return HttpResponse.json({ title: 'Miembro no encontrado', status: 404 }, { status: 404 })
    }
    const cuerpo = (await request.json()) as { rol: RolProyecto }
    miembro.rol = cuerpo.rol
    return new HttpResponse(null, { status: 204 })
  }),

  http.delete('/api/v1/proyectos/:id/miembros/:usuarioId', ({ params }) => {
    const proyecto = proyectosDb.find((p) => p.id === params.id)
    if (!proyecto) {
      return HttpResponse.json({ title: 'Proyecto no encontrado', status: 404 }, { status: 404 })
    }
    const miembro = proyecto.miembros.find((m) => m.usuarioId === params.usuarioId)
    if (miembro?.rol === 'ProductOwner') {
      const cantidadPo = proyecto.miembros.filter((m) => m.rol === 'ProductOwner').length
      if (cantidadPo <= 1) {
        return HttpResponse.json(
          {
            type: 'https://scrummate.local/errores/regla-negocio',
            title: 'RN-09: El proyecto debe tener al menos un Product Owner',
            status: 409,
          },
          { status: 409 },
        )
      }
    }
    proyecto.miembros = proyecto.miembros.filter((m) => m.usuarioId !== params.usuarioId)
    return new HttpResponse(null, { status: 204 })
  }),

  // ---- Sprints ----
  http.get('/api/v1/proyectos/:id/sprints', () => HttpResponse.json(sprintsDb.map(aSprint))),

  http.get('/api/v1/sprints/:id', ({ params }) => {
    const sprint = sprintsDb.find((s) => s.id === params.id)
    return sprint ? HttpResponse.json(aSprint(sprint)) : noEncontrado('Sprint no encontrado')
  }),

  http.post('/api/v1/proyectos/:id/sprints', async ({ request }) => {
    const cuerpo = (await request.json()) as { nombre: string; meta?: string; fechaInicio: string; fechaFin: string }
    const dias = (Date.parse(cuerpo.fechaFin) - Date.parse(cuerpo.fechaInicio)) / MS_DIA
    if (!(dias >= 7 && dias <= 28)) {
      return conflicto('RN-08: La fecha de fin debe ser posterior a la de inicio y el sprint debe durar de 1 a 4 semanas')
    }
    const nuevo: SprintMock = { id: `s-${sprintsDb.length + 1}`, ...cuerpo, estado: 'Planificado' }
    sprintsDb.push(nuevo)
    return HttpResponse.json(nuevo.id, { status: 201 })
  }),

  http.post('/api/v1/sprints/:id/iniciar', ({ params }) => {
    const sprint = sprintsDb.find((s) => s.id === params.id)
    if (!sprint) return noEncontrado('Sprint no encontrado')
    if (sprintsDb.some((s) => s.estado === 'Activo')) {
      return conflicto('RN-01: Solo puede haber un sprint activo por proyecto')
    }
    sprint.estado = 'Activo'
    return new HttpResponse(null, { status: 204 })
  }),

  http.post('/api/v1/sprints/:id/cerrar', ({ params }) => {
    const sprint = sprintsDb.find((s) => s.id === params.id)
    if (!sprint) return noEncontrado('Sprint no encontrado')
    const historias = historiasDb.filter((h) => h.sprintId === sprint.id)
    if (historias.some((h) => h.estado === 'EnRevision')) {
      return conflicto('RN-06: No se puede cerrar un sprint con historias En revisión')
    }
    historias
      .filter((h) => h.estado !== 'Hecho')
      .forEach((h) => {
        h.sprintId = undefined
        h.estado = 'PorHacer'
      })
    sprint.estado = 'Cerrado'
    return new HttpResponse(null, { status: 204 })
  }),

  http.post('/api/v1/sprints/:id/historias/:historiaId', ({ params }) => {
    const sprint = sprintsDb.find((s) => s.id === params.id)
    const historia = historiasDb.find((h) => h.id === params.historiaId)
    if (!sprint || !historia) return noEncontrado()
    if (historia.puntos == null) {
      return conflicto('RN-05: Una historia sin puntos no puede entrar a un sprint')
    }
    historia.sprintId = sprint.id
    return new HttpResponse(null, { status: 204 })
  }),

  http.delete('/api/v1/sprints/:id/historias/:historiaId', ({ params }) => {
    const historia = historiasDb.find((h) => h.id === params.historiaId && h.sprintId === params.id)
    if (!historia) return noEncontrado()
    historia.sprintId = undefined
    return new HttpResponse(null, { status: 204 })
  }),

  http.get('/api/v1/sprints/:id/tablero', ({ params }) => {
    const historias = historiasDb.filter((h) => h.sprintId === params.id)
    const tablero: Tablero = {
      sprintId: String(params.id),
      columnas: ESTADOS_KANBAN.map((estado) => {
        const deColumna = historias.filter((h) => h.estado === estado)
        return { estado, puntos: sumarPuntos(deColumna), historias: deColumna }
      }),
    }
    return HttpResponse.json(tablero)
  }),

  // ---- IA ----
  http.post('/api/v1/proyectos/:id/ia/historias', async ({ request }) => {
    const { idea } = (await request.json()) as { idea: string }
    const salida = {
      historias: [
        { titulo: `Registrar ${idea}`, comoUn: 'usuario', quiero: `registrar ${idea}`, para: 'llevar el control', prioridad: 'Alta' as const },
        { titulo: `Listar ${idea}`, comoUn: 'usuario', quiero: `ver la lista de ${idea}`, para: 'consultarlos rápido', prioridad: 'Media' as const },
        { titulo: `Exportar ${idea}`, comoUn: 'administrador', quiero: `exportar ${idea} a CSV`, para: 'compartirlos', prioridad: 'Baja' as const },
      ],
    }
    return HttpResponse.json({ sugerenciaId: registrarSugerencia({ tipo: 'Historias', salida }), ...salida })
  }),

  http.post('/api/v1/historias/:id/ia/criterios', ({ params }) => {
    const historiaId = String(params.id)
    if (!historiasDb.some((h) => h.id === historiaId)) return noEncontrado()
    const salida = {
      criterios: [
        { dado: 'que soy un usuario autenticado', cuando: 'completo el formulario', entonces: 'veo un mensaje de éxito' },
        { dado: 'que dejo un campo vacío', cuando: 'envío el formulario', entonces: 'veo el error del campo' },
      ],
    }
    return HttpResponse.json({ sugerenciaId: registrarSugerencia({ tipo: 'Criterios', historiaId, salida }), ...salida })
  }),

  http.post('/api/v1/historias/:id/ia/estimacion', ({ params }) => {
    const historiaId = String(params.id)
    if (!historiasDb.some((h) => h.id === historiaId)) return noEncontrado()
    const salida = { puntos: 5, justificacion: 'Complejidad media: un formulario, validación y un endpoint.' }
    return HttpResponse.json({ sugerenciaId: registrarSugerencia({ tipo: 'Estimacion', historiaId, salida }), ...salida })
  }),

  http.post('/api/v1/sprints/:id/ia/resumen', ({ params }) => {
    const historias = historiasDb.filter((h) => h.sprintId === params.id)
    const enRevision = historias.filter((h) => h.estado === 'EnRevision').map((h) => h.titulo)
    return HttpResponse.json({
      sugerenciaId: `ia-${siguienteSugerencia++}`,
      avance: `${historias.filter((h) => h.estado === 'Hecho').length} de ${historias.length} historias terminadas.`,
      bloqueos: enRevision.map((t) => `"${t}" espera revisión.`),
      riesgos: ['Quedan pocos días para cerrar el sprint.'],
      recomendacion: 'Revisar primero las historias en revisión para poder cerrar el sprint.',
    })
  }),

  http.post('/api/v1/ia/sugerencias/:id/aceptar', async ({ params, request }) => {
    const sugerencia = sugerenciasDb.get(String(params.id))
    if (!sugerencia) return noEncontrado('Sugerencia no encontrada')
    const { salidaEditadaJson } = (await request.json()) as { salidaEditadaJson?: string }
    const salida: unknown = salidaEditadaJson ? JSON.parse(salidaEditadaJson) : sugerencia.salida

    if (sugerencia.tipo === 'Historias') {
      for (const h of (salida as { historias: HistoriaSugerida[] }).historias) {
        historiasDb.push({
          id: `h-${historiasDb.length + 1}`,
          titulo: h.titulo,
          descripcion: `Como ${h.comoUn} quiero ${h.quiero} para ${h.para}`,
          prioridad: h.prioridad,
          estado: 'PorHacer',
          ordenBacklog: historiasDb.length,
        })
      }
    } else if (sugerencia.tipo === 'Criterios') {
      for (const c of (salida as { criterios: CriterioSugerido[] }).criterios) {
        criteriosDb.push({ id: `c-${criteriosDb.length + 1}`, historiaId: sugerencia.historiaId, ...c, cumplido: false })
      }
    } else {
      const historia = historiasDb.find((h) => h.id === sugerencia.historiaId)
      if (historia) historia.puntos = (salida as { puntos: number }).puntos
    }
    sugerenciasDb.delete(String(params.id))
    return new HttpResponse(null, { status: 204 })
  }),

  http.post('/api/v1/proyectos/:id/ia/chat', () => {
    const codificador = new TextEncoder()
    const stream = new ReadableStream({
      start(controller) {
        for (const fragmento of respuestaChatDemo) {
          controller.enqueue(codificador.encode(`data: ${fragmento}\n\n`))
        }
        controller.enqueue(codificador.encode('data: [DONE]\n\n'))
        controller.close()
      },
    })
    return new HttpResponse(stream, { headers: { 'Content-Type': 'text/event-stream' } })
  }),

  // ---- Reportes ----
  http.get('/api/v1/sprints/:id/burndown', ({ params }) => {
    const sprint = sprintsDb.find((s) => s.id === params.id)
    if (!sprint) return noEncontrado('Sprint no encontrado')
    const { puntosComprometidos: total, puntosCompletados: hechos } = aSprint(sprint)
    const inicio = Date.parse(sprint.fechaInicio)
    const dias = Math.round((Date.parse(sprint.fechaFin) - inicio) / MS_DIA)
    // Línea real simulada: baja de forma pareja hasta los puntos hechos, solo en la primera mitad.
    const diasConDatos = sprint.estado === 'Cerrado' ? dias : Math.floor(dias / 2)
    const burndown: Burndown = {
      sprintId: sprint.id,
      puntos: Array.from({ length: dias + 1 }, (_, i) => ({
        fecha: new Date(inicio + i * MS_DIA).toISOString().slice(0, 10),
        puntosIdeales: Math.round((total - (total * i) / dias) * 10) / 10,
        puntosRestantes: i <= diasConDatos ? Math.round(total - (hechos * i) / Math.max(diasConDatos, 1)) : undefined,
      })),
    }
    return HttpResponse.json(burndown)
  }),

  http.get('/api/v1/proyectos/:id/velocidad', () => {
    const velocidad: Velocidad[] = sprintsDb
      .filter((s) => s.estado !== 'Planificado')
      .map((s) => {
        const historico = velocidadHistorica[s.id]
        const { puntosComprometidos, puntosCompletados } = aSprint(s)
        return {
          sprintId: s.id,
          sprint: s.nombre,
          comprometidos: historico?.comprometidos ?? puntosComprometidos,
          completados: historico?.completados ?? puntosCompletados,
        }
      })
    return HttpResponse.json(velocidad)
  }),

  // ---- Épicas ----
  http.get('/api/v1/proyectos/:id/epicas', () => {
    return HttpResponse.json(epicasDb)
  }),

  http.post('/api/v1/proyectos/:id/epicas', async ({ request }) => {
    const cuerpo = (await request.json()) as { titulo: string; color: string }
    const nueva: EpicaMock = { id: `e-${epicasDb.length + 1}`, titulo: cuerpo.titulo, color: cuerpo.color }
    epicasDb.push(nueva)
    return HttpResponse.json(nueva, { status: 201 })
  }),

  // ---- Historias (backlog) ----
  http.get('/api/v1/proyectos/:id/historias', () => {
    return HttpResponse.json(historiasDb)
  }),

  http.post('/api/v1/proyectos/:id/historias', async ({ request }) => {
    const cuerpo = (await request.json()) as { titulo: string; descripcion?: string; prioridad: string; epicaId?: string }
    const nueva: HistoriaMock = {
      id: `h-${historiasDb.length + 1}`,
      titulo: cuerpo.titulo,
      descripcion: cuerpo.descripcion,
      prioridad: cuerpo.prioridad as Historia['prioridad'],
      estado: 'PorHacer',
      ordenBacklog: historiasDb.length,
      epicaId: cuerpo.epicaId,
    }
    historiasDb.push(nueva)
    return HttpResponse.json(nueva, { status: 201 })
  }),

  http.get('/api/v1/historias/:id', ({ params }) => {
    const historia = historiasDb.find((h) => h.id === params.id)
    if (!historia) return HttpResponse.json({ title: 'No encontrada', status: 404 }, { status: 404 })
    const criterios = criteriosDb.filter((c) => c.historiaId === params.id)
    return HttpResponse.json({ historia, criterios })
  }),

  http.put('/api/v1/historias/:id', async ({ params, request }) => {
    const historia = historiasDb.find((h) => h.id === params.id)
    if (!historia) return HttpResponse.json({ title: 'No encontrada', status: 404 }, { status: 404 })
    const cuerpo = (await request.json()) as Partial<Historia>
    Object.assign(historia, cuerpo)
    return new HttpResponse(null, { status: 204 })
  }),

  http.delete('/api/v1/historias/:id', ({ params }) => {
    historiasDb = historiasDb.filter((h) => h.id !== params.id)
    return new HttpResponse(null, { status: 204 })
  }),

  http.patch('/api/v1/historias/:id/estimacion', async ({ params, request }) => {
    const historia = historiasDb.find((h) => h.id === params.id)
    if (!historia) return HttpResponse.json({ title: 'No encontrada', status: 404 }, { status: 404 })
    const { puntos } = (await request.json()) as { puntos: number }
    historia.puntos = puntos
    return new HttpResponse(null, { status: 204 })
  }),

  http.patch('/api/v1/historias/:id/estado', async ({ params, request }) => {
    const historia = historiasDb.find((h) => h.id === params.id)
    if (!historia) return HttpResponse.json({ title: 'No encontrada', status: 404 }, { status: 404 })
    const { nuevoEstado } = (await request.json()) as { nuevoEstado: Historia['estado'] }
    if (nuevoEstado === 'Hecho') {
      const criterios = criteriosDb.filter((c) => c.historiaId === historia.id)
      if (historia.estado !== 'EnRevision' || criterios.some((c) => !c.cumplido)) {
        return conflicto('RN-07: Una historia pasa a Hecho solo desde En revisión y con todos sus criterios cumplidos')
      }
    }
    historia.estado = nuevoEstado
    return new HttpResponse(null, { status: 204 })
  }),

  http.patch('/api/v1/historias/:id/asignacion', async ({ params, request }) => {
    const historia = historiasDb.find((h) => h.id === params.id)
    if (!historia) return HttpResponse.json({ title: 'No encontrada', status: 404 }, { status: 404 })
    const { usuarioId } = (await request.json()) as { usuarioId: string | null }
    historia.asignadoAId = usuarioId ?? undefined
    return new HttpResponse(null, { status: 204 })
  }),

  http.post('/api/v1/historias/:id/criterios', async ({ params, request }) => {
    const { dado, cuando, entonces } = (await request.json()) as { dado: string; cuando: string; entonces: string }
    const nuevo: CriterioMock = { id: `c-${criteriosDb.length + 1}`, historiaId: String(params.id), dado, cuando, entonces, cumplido: false }
    criteriosDb.push(nuevo)
    return HttpResponse.json({ id: nuevo.id, dado, cuando, entonces, cumplido: false }, { status: 201 })
  }),

  http.patch('/api/v1/criterios/:id', async ({ params, request }) => {
    const criterio = criteriosDb.find((c) => c.id === params.id)
    if (!criterio) return HttpResponse.json({ title: 'No encontrado', status: 404 }, { status: 404 })
    const { cumplido } = (await request.json()) as { cumplido: boolean }
    criterio.cumplido = cumplido
    return new HttpResponse(null, { status: 204 })
  }),

  http.put('/api/v1/proyectos/:id/backlog/orden', async ({ request }) => {
    const { historiaIds } = (await request.json()) as { historiaIds: string[] }
    historiaIds.forEach((hId, index) => {
      const h = historiasDb.find((h) => h.id === hId)
      if (h) h.ordenBacklog = index
    })
    historiasDb.sort((a, b) => a.ordenBacklog - b.ordenBacklog)
    return new HttpResponse(null, { status: 204 })
  }),
]
