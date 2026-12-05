# Prompts del LLM

- Cada plantilla es un archivo `<nombre>.v<N>.md` con cabecera de metadatos y el texto del prompt.
- Las variables van entre llaves dobles: `{{idea}}`. Las reemplaza `FilePromptRepository.Renderizar`.
- Un cambio de prompt **crea una versión nueva** (`.v2.md`) y entra por PR como cualquier código.
- Responsable: Albert (Módulo A).
- La cabecera `variables: [...]` debe coincidir con las `{{variables}}` del texto: la prueba `FilePromptRepositoryTests` lo comprueba con cada plantilla.
- Si falta una variable al renderizar, la API falla en lugar de enviar un prompt incompleto al modelo.
- Para probar una plantilla a mano con Ollama encendido:
  `curl http://localhost:11434/api/chat -d '{"model":"qwen2.5:3b","stream":false,"format":"json","messages":[{"role":"user","content":"..."}]}'`
