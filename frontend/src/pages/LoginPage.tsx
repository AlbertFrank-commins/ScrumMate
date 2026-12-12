import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { z } from 'zod'
import { login } from '../api/auth'
import { extraerMensajeError } from '../api/cliente'
import Button from '../components/ui/Button'
import Card from '../components/ui/Card'
import Input from '../components/ui/Input'
import { useSesionStore } from '../store/sesionStore'
import { useToastStore } from '../store/toastStore'

const esquemaLogin = z.object({
  email: z.string().trim().min(1, 'El correo es obligatorio').email('Ingresa un correo válido'),
  password: z.string().min(1, 'La contraseña es obligatoria'),
})

type DatosLogin = z.infer<typeof esquemaLogin>

interface EstadoUbicacion {
  registrado?: boolean
}

/**
 * Ruta: /login · Público
 * Formulario de correo y contraseña; al entrar ir a /proyectos.
 * Responsable: Eliana (Módulo B). Diseño de referencia en Figma.
 */
export default function LoginPage() {
  const navigate = useNavigate()
  const location = useLocation()
  const iniciarSesion = useSesionStore((state) => state.iniciarSesion)
  const [errorApi, setErrorApi] = useState<string | null>(null)
  const registrado = Boolean((location.state as EstadoUbicacion | null)?.registrado)

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<DatosLogin>({
    resolver: zodResolver(esquemaLogin),
    defaultValues: { email: '', password: '' },
  })

  async function onSubmit(datos: DatosLogin) {
    setErrorApi(null)
    try {
      const sesion = await login(datos.email, datos.password)
      iniciarSesion(sesion.token, sesion.usuario)
      // Los avisos de intentos fallidos ya no aplican una vez dentro.
      useToastStore.getState().limpiarToasts()
      navigate('/proyectos', { replace: true })
    } catch (error) {
      setErrorApi(extraerMensajeError(error))
    }
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-fondo px-4 py-12">
      <div className="w-full max-w-md">
        <div className="mb-8 text-center">
          <h1 className="text-2xl font-bold text-slate-900">ScrumMate</h1>
          <p className="mt-1 text-sm text-slate-600">Inicia sesión para gestionar tus proyectos</p>
        </div>

        <Card>
          <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
            {registrado && (
              <p
                role="status"
                className="rounded-lg border border-green-200 bg-green-50 px-3 py-2 text-sm text-green-800"
              >
                Cuenta creada correctamente. Ya puedes iniciar sesión.
              </p>
            )}

            {errorApi && (
              <p
                role="alert"
                className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-peligro"
              >
                {errorApi}
              </p>
            )}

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
              autoComplete="current-password"
              placeholder="••••••••"
              error={errors.password?.message}
              {...register('password')}
            />

            <Button type="submit" cargando={isSubmitting} className="mt-2 w-full">
              Iniciar sesión
            </Button>
          </form>

          <p className="mt-6 text-center text-sm text-slate-600">
            ¿No tienes cuenta?{' '}
            <Link to="/registro" className="font-semibold text-primario hover:text-primario-oscuro">
              Regístrate
            </Link>
          </p>
        </Card>
      </div>
    </main>
  )
}
