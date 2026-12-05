import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import type { CrearHistoriaDto, Epica, Historia, Prioridad } from '../../api/tipos'
import Button from '../ui/Button'
import Input from '../ui/Input'

const schema = z.object({
  titulo: z.string().min(1, 'El título es obligatorio').max(200, 'Máximo 200 caracteres'),
  descripcion: z.string().optional(),
  prioridad: z.enum(['Baja', 'Media', 'Alta', 'Critica']),
  epicaId: z.string().optional(),
})

type FormValues = z.infer<typeof schema>

interface FormHistoriaProps {
  historiaInicial?: Historia
  epicas?: Epica[]
  onGuardar: (dto: CrearHistoriaDto) => void
  cargando?: boolean
}

export default function FormHistoria({ historiaInicial, epicas = [], onGuardar, cargando }: FormHistoriaProps) {
  const { register, handleSubmit, formState: { errors } } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      titulo: historiaInicial?.titulo ?? '',
      descripcion: historiaInicial?.descripcion ?? '',
      prioridad: (historiaInicial?.prioridad as Prioridad) ?? 'Media',
      epicaId: historiaInicial?.epicaId ?? '',
    },
  })

  function onSubmit(values: FormValues) {
    onGuardar({
      titulo: values.titulo,
      descripcion: values.descripcion || undefined,
      prioridad: values.prioridad as Prioridad,
      epicaId: values.epicaId || undefined,
    })
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <Input
        label="Título"
        {...register('titulo')}
        error={errors.titulo?.message}
        placeholder="Como [usuario] quiero..."
      />

      <div>
        <label htmlFor="descripcion" className="mb-1 block text-sm font-medium text-gray-700">
          Descripción
        </label>
        <textarea
          id="descripcion"
          {...register('descripcion')}
          rows={3}
          placeholder="Descripción opcional..."
          className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-1 focus:ring-primario"
        />
      </div>

      <div>
        <label htmlFor="prioridad" className="mb-1 block text-sm font-medium text-gray-700">
          Prioridad
        </label>
        <select
          id="prioridad"
          {...register('prioridad')}
          className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-1 focus:ring-primario"
        >
          <option value="Baja">Baja</option>
          <option value="Media">Media</option>
          <option value="Alta">Alta</option>
          <option value="Critica">Crítica</option>
        </select>
        {errors.prioridad && <p role="alert" className="mt-1 text-xs text-peligro">{errors.prioridad.message}</p>}
      </div>

      {epicas.length > 0 && (
        <div>
          <label htmlFor="epicaId" className="mb-1 block text-sm font-medium text-gray-700">
            Épica
          </label>
          <select
            id="epicaId"
            {...register('epicaId')}
            className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-1 focus:ring-primario"
          >
            <option value="">Sin épica</option>
            {epicas.map((e) => (
              <option key={e.id} value={e.id}>
                {e.titulo}
              </option>
            ))}
          </select>
        </div>
      )}

      <div className="flex justify-end pt-2">
        <Button type="submit" variante="primario" cargando={cargando}>
          Guardar historia
        </Button>
      </div>
    </form>
  )
}
