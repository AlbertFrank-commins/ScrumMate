import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import type { CrearSprintDto } from '../../api/tipos'
import { esquemaSprint, type ValoresSprint } from '../../lib/validaciones'
import Button from '../ui/Button'
import Input from '../ui/Input'

interface FormSprintProps {
  onGuardar: (dto: CrearSprintDto) => void | Promise<void>
  cargando?: boolean
}

/**
 * Formulario de alta de sprint (solo Scrum Master).
 * Responsable: Eliana (Módulo B).
 */
export default function FormSprint({ onGuardar, cargando }: FormSprintProps) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ValoresSprint>({
    resolver: zodResolver(esquemaSprint),
    defaultValues: { nombre: '', meta: '', fechaInicio: '', fechaFin: '' },
  })

  function onSubmit(valores: ValoresSprint) {
    return onGuardar({
      nombre: valores.nombre.trim(),
      meta: valores.meta?.trim() || undefined,
      fechaInicio: valores.fechaInicio,
      fechaFin: valores.fechaFin,
    })
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4" noValidate>
      <Input label="Nombre" placeholder="Sprint 3" {...register('nombre')} error={errors.nombre?.message} />

      <div className="flex flex-col gap-1">
        <label htmlFor="meta-sprint" className="text-sm font-medium text-slate-700">
          Meta del sprint
        </label>
        <textarea
          id="meta-sprint"
          rows={2}
          {...register('meta')}
          className="rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
          placeholder="¿Qué valor entregará este sprint?"
        />
      </div>

      <div className="grid grid-cols-2 gap-4">
        <Input label="Fecha de inicio" type="date" {...register('fechaInicio')} error={errors.fechaInicio?.message} />
        <Input label="Fecha de fin" type="date" {...register('fechaFin')} error={errors.fechaFin?.message} />
      </div>

      <div className="flex justify-end">
        <Button type="submit" cargando={cargando}>
          Crear sprint
        </Button>
      </div>
    </form>
  )
}
