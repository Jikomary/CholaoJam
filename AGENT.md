# CholaoJam

Juego 2D de game jam: el jugador atiende una fila de clientes preparando su "cholado" (postre colombiano de hielo raspado) a través de una secuencia de minijuegos (fruta, hielo, lechera, limón, sirope). Cada cliente tiene una receta ideal; al final se evalúa qué tan bien quedó el cholado y el cliente reacciona con diálogo y sprite propios.

## Stack

- **Lenguaje:** C# (Unity)
- **Motor:** Unity 6000.3.20f1 — ver `ProjectSettings/ProjectVersion.txt` como fuente de verdad de la versión
- **Render pipeline:** Universal Render Pipeline (URP) 17.3.0, proyecto 2D
- **Audio:** FMOD (FMODUnity + módulos Editor/Haptics/Resonance)
- **UI:** uGUI + TextMesh Pro
- **Input:** Unity Input System
- **2D tooling:** Tilemap, Sprite Shape, Aseprite Importer, PSD Importer
- **Tests:** Unity Test Framework (paquete instalado, sin suite todavía)
- **Control de versiones:** Git, remoto `github.com/Jikomary/CholaoJam`

## Comandos

Unity no se maneja por CLI de dev/build como un proyecto web; los "comandos" equivalentes son:

- **Abrir el proyecto** — Unity Hub → abrir con el editor `6000.3.20f1` (debe coincidir con `ProjectSettings/ProjectVersion.txt`).
- **Ejecutar tests** — Window → General → Test Runner (pestañas EditMode / PlayMode). Deben pasar antes de dar por cerrada una tarea que los incluya.
- **Build** — File → Build Settings, o vía CLI con `Unity -batchmode -projectPath . -executeMethod <Método> -quit` si se automatiza más adelante.
- **Play Mode** — la validación principal de un cambio de gameplay/feel es jugarlo en el Editor, no solo compilar.

## Estructura del proyecto

- `Assets/Scripts/Core/` — reservado para sistemas compartidos/transversales (hoy vacío).
- `Assets/Scripts/Gameplay/` — estado del cholado y flujo de clientes: `CholadoGameState` (singleton persistente que guarda receta ideal, resultados de minijuegos, selección del jugador y evalúa satisfacción), `ClientSequenceManager`, `ClientMover`, `CholadoVisual`.
- `Assets/Scripts/Minigames/<Nombre>/` — un controller por minijuego (`Fruta`, `Ice`, `Lechera`, `Limon`, `Sirope`), más orquestadores comunes (`MinigamesScene`, `MinigameExit`, `MinigameInstructionsController`).
- `Assets/Scripts/UI/` — menú principal, diálogos, cortinas de transición, volumen.
- `Assets/Scripts/Data/` — `ClientProfile` (ScriptableObject), `ClientMoodAnimator`, `SceneLoader`, `TutorialController`, `MusicModulations`.
- `Assets/ScriptableObjetcs/` — instancias de `ClientProfile` (`Juancho`, `Luisa`, `DoñaMarta`). *(el nombre de la carpeta tiene ese typo desde el origen del proyecto — no renombrarla sin avisar, romper referencias de asset no vale la pena por cosmética).*
- `Assets/Scenes/{Menus,Interfaz,Minigames}` — escenas activas del juego.
- `Assets/_Recovery/` — escenas de auto-recuperación que genera Unity tras un crash. No es contenido del juego; no borrar ni usar sin confirmar con el usuario primero.
- `Assets/Prefabs/{Clients,UI,Minigames,Config}`, `Assets/Audio/{Music,SFX}`, `Assets/Plugins/FMOD/` — assets de soporte.

## Modelo de dominio

- **`ClientProfile` (ScriptableObject)** — receta ideal del cliente en 3 dimensiones (`idealFrio`, `idealDulzor`, `idealFruta`, escala 0=Bajo/1=Medio/2=Alto), diálogos ("OIGA"), líneas y sprites de reacción por nivel de satisfacción.
- **`CholadoGameState` (singleton, `DontDestroyOnLoad`)** — estado del cholado en preparación para el cliente actual: `resultX` (lo que dio el minijuego), `selectedX` (lo que eligió el jugador), `hasX` (progreso). `EvaluateCurrentCholado()` compara ideal vs. selección vs. resultado y devuelve `Bad/Ok/Perfect`.
- Cada minijuego nuevo debe alimentar sus `resultX` a `CholadoGameState` siguiendo el mismo contrato que los minijuegos existentes.

## Convenciones

- Un minijuego nuevo = carpeta propia en `Assets/Scripts/Minigames/<Nombre>/` con su `<Nombre>MiniGameController.cs`, siguiendo el patrón de los minijuegos existentes.
- PascalCase para clases y métodos públicos; camelCase para campos privados y variables locales (como ya está en el código existente).
- Identificadores de dominio en español (`clientName`, `idealFrio`, `cholado`, etc.) para mantener consistencia con el resto del proyecto — no mezclar a mitad de sistema con inglés.
- Managers globales que deben persistir entre escenas usan el patrón `public static X Instance` + `Awake()` (como `CholadoGameState`), no un framework de DI.
- **Para funcionalidad nueva y transversal** (comunicación entre sistemas que hoy no se conocen entre sí) preferir **ScriptableObject Event Channels** en vez de agregar más referencias directas o más singletons. No es obligatorio refactorizar lo ya existente, pero sí el patrón por defecto para lo nuevo.
- Tests con Unity Test Framework para lógica no trivial y sin dependencia de frame-by-frame (p. ej. `EvaluateDimension`/`EvaluateCurrentCholado`, reglas de puntuación de un minijuego). El feel/timing de los minijuegos se valida jugando en el Editor, no con tests automatizados.

## No hagas

**Regla general: nada que pueda romper el juego o el proyecto sin permiso explícito primero.** Ante la duda de si una acción es "suficientemente grande" para avisar, avisa. Esto incluye (sin limitarse a):

- **No instalar, actualizar ni quitar paquetes/dependencias** (Package Manager, `Packages/manifest.json`, plugins/`.unitypackage`, SDKs nativos como FMOD) sin mostrar qué se va a instalar y para qué, y esperar el OK.
- **No cambiar configuración de `ProjectSettings/`** que afecte a todo el proyecto (Player Settings, Build Target, Scripting Backend, Graphics/Render Pipeline settings, Input Actions del proyecto) sin confirmar antes — un cambio ahí puede romper el build o el comportamiento en todas las escenas, no solo en la que se está tocando.
- **No modificar ni borrar scripts, escenas, prefabs o ScriptableObjects existentes** fuera del alcance ya acordado en la tarea o en `specs/features/.../plan.md` — si en el camino parece necesario tocar algo no contemplado, parar y preguntar antes de hacerlo.
- No renombrar ni mover archivos dentro de `Assets/` fuera del Editor de Unity (rompe GUIDs de los `.meta`); si hace falta mover algo desde terminal, mover también su `.meta` correspondiente junto al archivo.
- No tocar ni borrar `Assets/_Recovery/` sin confirmar con el usuario.
- No commitear `Library/`, `Temp/`, `Logs/`, `ProfilerCaptures/`, `UserSettings/` ni los `mono_crash.mem.*.blob` sueltos en la raíz — ya están (o deberían estar) cubiertos por `.gitignore`; revisar `git status` antes de un `git add` amplio.
- No hacer `git push`, `git reset`/`git checkout` destructivo, ni resolver conflictos descartando cambios, sin confirmar — el repo es compartido con el equipo en GitHub y puede haber trabajo sin commitear.
- No inventar mecánicas de minijuego o balance de receta que no estén en `specs/` o confirmadas con el usuario.
- Después de cualquier cambio de código o de `ProjectSettings/`, decir explícitamente qué se tocó y qué hay que probar en el Editor antes de asumir que el juego sigue funcionando — no dar por hecho que compila/corre igual sin decirlo.

## Flujo de trabajo

- Antes de una tarea no trivial (nuevo minijuego, cambio de arquitectura, refactor grande), documentarla en `specs/features/NNN-nombre-feature/` (`spec.md` → `plan.md` → `tasks.md`) y esperar el OK del usuario antes de tocar código.
- Una tarea a la vez; al terminar, decir qué cambió y qué falta probar en el Editor para que el usuario lo revise jugando.
- Si no estás seguro al 80% de una regla de gameplay/balance, pregunta — no inventes valores de receta ni de dificultad.

## Documentación

- `specs/constitution/mission.md` — qué es CholaoJam y para quién.
- `specs/constitution/tech-stack.md` — stack, módulos clave y límites técnicos (más detallado que este archivo).
- `specs/constitution/roadmap.md` — qué está hecho y qué sigue.
- `specs/features/` — una carpeta por feature nueva (spec + plan + tareas).
