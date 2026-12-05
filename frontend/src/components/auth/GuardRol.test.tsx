import { act, render, screen } from '@testing-library/react'
import { useProyectoStore } from '../../store/proyectoStore'
import GuardRol from './GuardRol'

describe('GuardRol', () => {
  beforeEach(() => {
    useProyectoStore.setState({ proyectoActivoId: null, rolActual: null })
  })

  it('oculta los hijos cuando el rol no tiene permiso o no hay rol', () => {
    const { rerender } = render(
      <GuardRol accion="gestionarSprint">
        <button type="button">Iniciar sprint</button>
      </GuardRol>,
    )
    expect(screen.queryByRole('button', { name: 'Iniciar sprint' })).not.toBeInTheDocument()

    act(() => {
      useProyectoStore.getState().seleccionarProyecto('1', 'Desarrollador')
    })
    rerender(
      <GuardRol accion="gestionarSprint">
        <button type="button">Iniciar sprint</button>
      </GuardRol>,
    )
    expect(screen.queryByRole('button', { name: 'Iniciar sprint' })).not.toBeInTheDocument()
  })

  it('muestra los hijos cuando el rol tiene permiso', () => {
    useProyectoStore.getState().seleccionarProyecto('1', 'ScrumMaster')
    render(
      <GuardRol accion="gestionarSprint">
        <button type="button">Iniciar sprint</button>
      </GuardRol>,
    )
    expect(screen.getByRole('button', { name: 'Iniciar sprint' })).toBeInTheDocument()
  })
})
