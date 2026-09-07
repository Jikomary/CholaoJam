# Tech stack y convenciones

_Cómo está construido CholaoJam y las reglas que todo el código debe respetar. Ningún plan de feature debería contradecir esto._

## Tecnologías

- **Lenguaje:** C#
- **Motor:** Unity 6000.3.20f1 — la versión real vive en `ProjectSettings/ProjectVersion.txt`; si cambia, actualizar aquí también.
- **Render pipeline:** Universal Render Pipeline (URP) 17.3.0, proyecto 2D.
- **Audio:** FMOD (`com.fmod` vía `FMODUnity` + módulos Editor/Haptics/Resonance). No usar `AudioSource`/`AudioMixer` nativos de Unity para audio de gameplay — todo pasa por FMOD.
- **UI:** uGUI (Canvas) + TextMesh Pro.
- **Input:** Unity Input System (`com.unity.inputsystem`), no el Input Manager legacy.
- **2D tooling:** Tilemap, Sprite Shape, Aseprite Importer, PSD Importer.
- **Tests:** Unity Test Framework (`com.unity.test-framework` 1.6.0) instalado; sin suite todavía — se añade a medida que se documenten features en `specs/features/`.
- **Control de versiones:** Git, remoto `github.com/Jikomary/CholaoJam`. `.gitattributes` normaliza a LF; no hay Git LFS configurado — evitar meter binarios pesados nuevos sin acordarlo antes.

## Archivos / módulos clave

- `Assets/Scripts/Core/` — reservado para sistemas compartidos/transversales (vacío hoy; primer candidato para Event Channels si se adoptan).
- `Assets/Scripts/Gameplay/CholadoGameState.cs` — singleton persistente (`DontDestroyOnLoad`) con el estado del cholado del cliente actual y la lógica de evaluación de satisfacción.
- `Assets/Scripts/Gameplay/ClientSequenceManager.cs` — orquesta el orden y avance de clientes.
- `Assets/Scripts/Minigames/<Nombre>/` — un controller por minijuego (`Fruta`, `Ice`, `Lechera`, `Limon`, `Sirope`) + orquestadores compartidos (`MinigamesScene`, `MinigameExit`, `MinigameInstructionsController`).
- `Assets/Scripts/Data/ClientProfile.cs` — definición del ScriptableObject de perfil de cliente.
- `Assets/ScriptableObjetcs/` — instancias de `ClientProfile` (`Juancho`, `Luisa`, `DoñaMarta`). *(typo histórico en el nombre de carpeta — no renombrar sin avisar, rompe referencias de asset.)*
- `Assets/_Recovery/` — escenas de auto-recuperación de Unity tras crashes; no es contenido de juego.

## Comandos

- **Abrir proyecto** — Unity Hub con el editor `6000.3.20f1`.
- **Tests** — Window → General → Test Runner (EditMode/PlayMode).
- **Build** — File → Build Settings (manual); no hay pipeline de build automatizado todavía.
- **Validación de gameplay** — Play Mode en el Editor; es la validación principal para minijuegos y *feel*.

## Modelo de datos / dominio

- **`ClientProfile` (ScriptableObject)** — `clientName`, `portrait`, diálogos (`oigaLines`, `oigaKeywords`), receta ideal (`idealFrio`/`idealDulzor`/`idealFruta`, 0=Bajo/1=Medio/2=Alto), líneas y sprites de reacción por nivel (`reactionPerfectLines`/`reactionOkLines`/`reactionBadLines`, `reactionChimba`/`reactionMelo`/`reactionPaila`).
- **`CholadoGameState`** — por cliente actual: `resultX` (salida del minijuego), `selectedX` (elección del jugador), `hasX` (progreso booleano). `EvaluateDimension` compara ideal/selección/resultado por dimensión; `EvaluateCurrentCholado()` suma las 3 dimensiones y devuelve `Bad` (<3), `Ok` (3-4) o `Perfect` (≥5).
- Todo minijuego nuevo debe escribir su resultado en el `resultX` correspondiente de `CholadoGameState` siguiendo este mismo contrato de escala 0/1/2.

## Convenciones

- PascalCase para clases, métodos públicos y propiedades; camelCase para campos privados/serializados y variables locales (consistente con el código existente).
- Identificadores de dominio en español (`clientName`, `idealFrio`, `cholado`, `oigaLines`...) — no mezclar a mitad de sistema con nombres en inglés.
- Un minijuego nuevo = carpeta propia `Assets/Scripts/Minigames/<Nombre>/` con `<Nombre>MiniGameController.cs`, siguiendo el patrón de los minijuegos existentes.
- Managers globales persistentes usan `public static X Instance` + `Awake()` (patrón de `CholadoGameState`), no un framework de DI.
- **Arquitectura por defecto para lo nuevo:** cuando dos sistemas necesiten comunicarse sin conocerse directamente, preferir **ScriptableObject + Event Channels** en vez de sumar más singletons o referencias cruzadas. No es obligatorio refactorizar el código ya existente.
- Tests con Unity Test Framework para lógica pura y determinista (cálculos de puntuación/evaluación, reglas de negocio de un minijuego). El *feel*/timing se valida jugando, no con asserts.

## Estilo visual

- Arte 2D en `Assets/Images/Sprites/`; tipografías vía TextMesh Pro en `Assets/Fonts/` y `Assets/TextMesh Pro/Fonts/`.
- Sin guía de paleta/tokens formal todavía — seguir el arte y estilo ya presente en las escenas existentes al añadir UI o sprites nuevos.

## Límites duros

- No renombrar/mover nada dentro de `Assets/` fuera del Editor de Unity; si se hace desde terminal, mover también el `.meta` correspondiente.
- No tocar/borrar `Assets/_Recovery/` sin confirmar con el usuario.
- No commitear `Library/`, `Temp/`, `Logs/`, `ProfilerCaptures/`, `UserSettings/` ni `mono_crash.mem.*.blob` sueltos en la raíz.
- No hacer `git push` a `main` sin confirmar — repo compartido con el equipo.
- No agregar/actualizar paquetes en `Packages/manifest.json` sin avisar antes.
- Si se edita un `.unity`/`.prefab` directamente como texto (Unity cerrado): al parentar un GameObject nuevo, verificar primero con `grep "^--- !u!224 &<fileID>"` (o `!u!4` para Transform) que el objeto destino NO sea `stripped` (parte de una instancia de prefab anidada). Parentar bajo un objeto `stripped` falla silenciosamente: Unity no resuelve la referencia y convierte el nuevo objeto en raíz de la escena, fuera de cualquier Canvas, sin avisar. Solo parentar bajo objetos planos (sin `stripped`), típicamente el Canvas raíz de la escena.
