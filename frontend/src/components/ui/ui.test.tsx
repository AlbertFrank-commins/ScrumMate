import { fireEvent, render, screen } from '@testing-library/react'
import Badge from './Badge'
import Button from './Button'
import Card from './Card'
import Input from './Input'
import Modal from './Modal'
import Spinner from './Spinner'
import Toast from './Toast'

describe('Componentes UI base', () => {
  it('Button renderiza variantes, ejecuta onClick y bloquea cuando cargando=true', () => {
    const onClick = vi.fn()
    const { rerender } = render(
      <Button variante="secundario" onClick={onClick}>
        Guardar
      </Button>,
    )

    const boton = screen.getByRole('button', { name: 'Guardar' })
    fireEvent.click(boton)
    expect(onClick).toHaveBeenCalledTimes(1)

    rerender(
      <Button cargando onClick={onClick}>
        Guardar
      </Button>,
    )
    expect(screen.getByRole('button', { name: /Guardar/i })).toBeDisabled()
    expect(screen.getByRole('status')).toBeInTheDocument()
  })

  it('Input vincula la etiqueta al campo y muestra el error accesible', () => {
    render(
      <Input label="Correo electrónico" error="Campo obligatorio" placeholder="tu@correo.com" />,
    )

    const campo = screen.getByLabelText('Correo electrónico')
    expect(campo).toHaveAttribute('aria-invalid', 'true')
    expect(screen.getByRole('alert')).toHaveTextContent('Campo obligatorio')
  })

  it('Badge muestra el texto con la variante de color solicitada', () => {
    render(<Badge texto="Sugerido por IA" color="ia" />)
    const etiqueta = screen.getByText('Sugerido por IA')
    expect(etiqueta).toHaveClass('bg-purple-100')
  })

  it('Card renderiza título opcional y contenido hijo', () => {
    render(
      <Card titulo="Resumen">
        <p>Contenido de prueba</p>
      </Card>,
    )
    expect(screen.getByText('Resumen')).toBeInTheDocument()
    expect(screen.getByText('Contenido de prueba')).toBeInTheDocument()
  })

  it('Modal no renderiza si abierto=false y cierra con Escape o botón cerrar', () => {
    const onCerrar = vi.fn()
    const { rerender } = render(
      <Modal abierto={false} titulo="Nueva historia" onCerrar={onCerrar}>
        Cuerpo
      </Modal>,
    )
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument()

    rerender(
      <Modal abierto titulo="Nueva historia" onCerrar={onCerrar}>
        Cuerpo
      </Modal>,
    )
    expect(screen.getByRole('dialog', { name: 'Nueva historia' })).toBeInTheDocument()

    fireEvent.keyDown(document, { key: 'Escape' })
    expect(onCerrar).toHaveBeenCalledTimes(1)

    fireEvent.click(screen.getByRole('button', { name: 'Cerrar modal' }))
    expect(onCerrar).toHaveBeenCalledTimes(2)
  })

  it('Spinner expone role="status" accesible', () => {
    render(<Spinner tamano={24} etiqueta="Cargando tablero" />)
    expect(screen.getByRole('status', { name: 'Cargando tablero' })).toBeInTheDocument()
  })

  it('Toast usa role="status" para éxito, role="alert" para error y permite cerrar', () => {
    const onCerrar = vi.fn()
    const { rerender } = render(<Toast mensaje="Historia guardada" tipo="exito" />)
    expect(screen.getByRole('status')).toHaveTextContent('Historia guardada')

    rerender(<Toast mensaje="Error al guardar" tipo="error" onCerrar={onCerrar} />)
    expect(screen.getByRole('alert')).toHaveTextContent('Error al guardar')

    fireEvent.click(screen.getByRole('button', { name: 'Cerrar notificación' }))
    expect(onCerrar).toHaveBeenCalledTimes(1)
  })
})
