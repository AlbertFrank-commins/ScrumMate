import { z } from 'zod'

const MS_DIA = 24 * 60 * 60 * 1000

/** RN-08 (solo para avisar antes de enviar; la regla real la valida la API). */
export const esquemaSprint = z
  .object({
    nombre: z.string().trim().min(1, 'El nombre es obligatorio').max(80, 'Máximo 80 caracteres'),
    meta: z.string().optional(),
    fechaInicio: z.string().min(1, 'La fecha de inicio es obligatoria'),
    fechaFin: z.string().min(1, 'La fecha de fin es obligatoria'),
  })
  .superRefine((valores, ctx) => {
    const inicio = Date.parse(valores.fechaInicio)
    const fin = Date.parse(valores.fechaFin)
    if (Number.isNaN(inicio) || Number.isNaN(fin)) return
    if (fin <= inicio) {
      ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['fechaFin'], message: 'La fecha de fin debe ser posterior a la de inicio' })
      return
    }
    const dias = (fin - inicio) / MS_DIA
    if (dias < 7 || dias > 28) {
      ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['fechaFin'], message: 'El sprint debe durar de 1 a 4 semanas' })
    }
  })

export type ValoresSprint = z.infer<typeof esquemaSprint>
