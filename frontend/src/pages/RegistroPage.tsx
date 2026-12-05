import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Link, useNavigate } from 'react-router-dom'
import { z } from 'zod'
import { registrar } from '../api/auth'
import { extraerMensajeError } from '../api/cliente'
import Button from '../components/ui/Button'
import Card from '../components/ui/Card'
import Input from '../components/ui/Input'

const esquemaRegistro = z
  .object({
    nombre: z.string().trim().min(2, 'El nombre debe tener al menos 2 caracteres'),
    email: z.string().trim().min(1, 'El correo es obligatorio').email('Ingresa un correo válido'),
    password: z.string().min(6, 'La contraseña debe tener al menos 6 caracteres'),
    confirmarPassword: z.string().min(1, 'Confirma tu contraseña'),
  })
  .refine((datos) => datos.password === datos.confirmarPassword, {
    message: 'Las contraseñas no coinciden',
    path: ['confirmarPassword'],
  })

type DatosRegistro = z.infer<typeof esquemaRegistro>

/**
 * Ruta: /registro · Público
 * Formulario de alta de usuario.
 * Responsable: Eliana (Módulo B). Diseño de referencia en Figma.
 */
export default function RegistroPage() {
  const navigate = useNavigate()
  const [errorApi, setErrorApi] = useState<string | null>(null)

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<DatosRegistro>({
    resolver: zodResolver(esquemaRegistro),
    defaultValues: { nombre: '', email: '', password: '', confirmarPassword: '' },
  })

  async function onSubmit(datos: DatosRegistro) {
    setErrorApi(null)
    try {
      await registrar(datos.nombre, datos.email, datos.password)
      navigate('/login', { replace: true, state: { registrado: true } })
    } catch (error) {
      setErrorApi(extraerMensajeError(error))
    }
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-fondo px-4 py-12">
      <div className="w-full max-w-md">
        <div className="mb-8 text-center">
          <h1 className="text-2xl font-bold text-slate-900">Crear cuenta</h1>
          <p className="mt-1 text-sm text-slate-600">Regístrate para comenzar en ScrumMate</p>
        </div>

        <Card>
          <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
            {errorApi && (
              <p
                role="alert"
                className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-peligro"
              >
                {errorApi}
              </p>
            )}

            <Input
              label="Nombre completo"
              type="text"
              autoComplete="name"
              placeholder="Eliana Montero"
              error={errors.nombre?.message}
              {...register('nombre')}
            />

            <Input
              label="Correo electrónico"
              type="email"
              autoComplete="email"
              placeholder="tu@correo.com"
              error={errors.email?.message}
              {...register('email')}
            />

            <Input
              label="Contraseña"
              type="password"
              autoComplete="new-password"
              placeholder="Mínimo 6 caracteres"
              error={errors.password?.message}
              {...register('password')}
            />

            <Input
              label="Confirmar contraseña"
              type="password"
              autoComplete="new-password"
              placeholder="Repite tu contraseña"
              error={errors.confirmarPassword?.message}
              {...register('confirmarPassword')}
            />

            <Button type="submit" cargando={isSubmitting} className="mt-2 w-full">
              Crear cuenta
            </Button>
          </form>

          <p className="mt-6 text-center text-sm text-slate-600">
            ¿Ya tienes cuenta?{' '}
            <Link to="/login" className="font-semibold text-primario hover:text-primario-oscuro">
              Inicia sesión
            </Link>
          </p>
        </Card>
      </div>
    </main>
  )
}
