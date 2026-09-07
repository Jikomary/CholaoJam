# 001 · Port a Android — Plan

## Enfoque

Migrar el input de cada minijuego de teclado/mouse directo (`Keyboard.current`, `Mouse.current`) a botones de UI táctiles visibles, reutilizando el Input System ya instalado — sin cambiar de paquete de input ni tocar el core de evaluación (`CholadoGameState`) o el contenido (`ClientProfile`). En paralelo se ajustan los Player Settings de Android para dejar el build listo para Google Play (identifier, orientación fija landscape, target SDK, formato `.aab`, ícono adaptativo). El código de teclado/mouse existente se mantiene funcionando (no se borra) para poder seguir probando en el Editor con mouse/teclado; los botones táctiles se agregan al lado, no lo reemplazan.

## Implementación

1. **Player Settings (Android)** — vía Unity Editor (Project Settings → Player):
   - Definir `applicationIdentifier` para Android con el package name real a publicar.
   - Fijar `defaultScreenOrientation` a Landscape (desactivar autorotación a portrait/portrait-upside-down; permitir landscape left/right para que gire con el dispositivo).
   - Revisar `AndroidTargetSdkVersion` (hoy `0` = automático) contra el mínimo vigente exigido por Google Play al momento de publicar.
   - Confirmar `AndroidTargetArchitectures` (hoy ARM64 only) y Scripting Backend IL2CPP (ya configurado) se mantienen — son los requeridos por Play Store.
   - Configurar ícono adaptativo de Android (foreground/background layers) en Player Settings → Icon.

2. **Fruta** (`FruitMiniGameController.cs`) — agregar un botón de UI "Cortar" en la escena del minijuego cuyo `OnClick` llame al mismo método que hoy dispara `kb.spaceKey.wasPressedThisFrame` (extraer esa llamada a un método público, ej. `TriggerCut()`, invocado tanto por el teclado como por el botón).

3. **Limón** (`LemonMiniGameController.cs`) — agregar dos botones de UI (izquierda/derecha) cuyos `OnClick`/`OnPointerDown` llamen al mismo flujo que hoy disparan `kb.aKey`/`kb.dKey` (extraer a métodos públicos `TapLeft()`/`TapRight()` que validen `_expectingLeft` igual que ahora).

4. **Lechera** (`CupMouseMover.cs`) — cambiar `Mouse mouse` por `Pointer.current` (clase base común a `Mouse` y `Touchscreen` en el Input System): usar `Pointer.current.press.wasPressedThisFrame` / `.wasReleasedThisFrame` / `.isPressed` y `Pointer.current.position.ReadValue()` en vez de los específicos de `Mouse`. Esto cubre touch y mouse con el mismo código, sin rama especial por plataforma.

5. **Ice/Güiro** (`Guiro.cs`, `Ice.cs`, `IceMiniGameController.cs`) y **Sirope** (`SiropeMiniGameController.cs`) — ambos minijuegos leen `Keyboard.current.spaceKey` directo en su `Update()` para el "mantener presionado" (igual que Fruta/Limón, no hay un `InputAction` propio que buscar ahí). En paralelo, `Guiro`/`Ice` reciben `OnGiro`/`OnRueda` desde un `PlayerInput` conectado a la acción `Jump` del asset `InputSystem_Actions.inputactions` (bindeada a `<Keyboard>/space`), gatillado por `IceMiniGameController.MachineInputEnabled` — es la misma tecla Space por dos caminos distintos (fill del controller + rotación/partículas visuales). Se agregó un botón de UI "Mantener" con `PointerDown`/`PointerUp` que llama a `OnTouchHoldStart()`/`OnTouchHoldEnd()`, sin quitar el binding de teclado existente.

6. **UI responsive en landscape** — revisar `Canvas Scaler` (modo "Scale With Screen Size", referencia landscape ej. 1920×1080) en cada escena de minijuego y menú; reubicar los botones táctiles nuevos para que no tapen la barra de corte / medidor / vaso de cada minijuego; verificar Safe Area en el dispositivo de prueba (notch/barra de estado).

7. **Build Android** — cambiar Build Target a Android, generar primero un `.apk` de desarrollo para iterar rápido en el dispositivo físico; una vez validados los criterios de aceptación, generar el `.aab` firmado para Play Store (requiere keystore — ver Riesgos).

8. **Validación de audio FMOD** — confirmar que el banco de FMOD se construye para Android (libs nativas ya presentes en `Assets/Plugins/FMOD/platforms/android`) y probar música/SFX en el dispositivo físico.

9. **Assets de Play Store (mínimo para dejar publicable)** — ícono adaptativo, y placeholders para ficha (título, descripción, capturas) que el usuario complete antes de enviar a revisión — redactar el contenido final queda fuera de esta feature.

## Decisiones

- **Botones de UI en vez de gestos directos sobre los objetos** — decisión del usuario: más claro para quien nunca jugó la versión de PC, aunque implica agregar elementos de UI nuevos por minijuego.
- **Mantener el Input System actual** (no migrar a Input Manager legacy) — `Guiro`/`Ice` ya lo usan vía `InputAction.CallbackContext`; es la vía soportada por Unity para touch.
- **`Pointer.current` en vez de forzar mouse-desde-touch** en Lechera — evita simulaciones frágiles; es la forma soportada por el Input System para código que debe funcionar igual con mouse (Editor) y touch (Android).
- **No tocar `CholadoGameState` ni `ClientProfile`** — el port es de input/plataforma; el balance de recetas no cambia.
- **Landscape fijo** — decisión del usuario: coincide con el layout actual pensado para PC y evita rehacer todo el layout en portrait.
- **Apuntar a Play Store desde ya** (`.aab`, target SDK vigente, ícono adaptativo) — decisión del usuario; se agregan esos requisitos al alcance en vez de dejarlos para una feature aparte.

## Riesgos

- **Keystore de firma no definido** — para generar el `.aab` final hace falta un keystore de release; si no existe uno, hay que crearlo y guardarlo de forma segura (fuera del repo). Mitigación: crear el keystore como una tarea explícita antes del build final, y NO commitearlo — solo confirmar con el usuario cómo lo va a resguardar.
- **Bindings de Ice/Sirope no localizados con certeza** — falta confirmar en qué asset de Input Actions viven exactamente los bindings de "mantener presionado". Mitigación: la primera tarea de ese punto es ubicar el binding real antes de tocarlo.
- **Target SDK de Play Store cambia con el tiempo** — el valor "vigente" hoy puede no serlo al momento de publicar. Mitigación: revisar el requisito en Play Console justo antes de subir el `.aab`, no fijarlo de memoria ahora.
- **FMOD en Android sin probar aún** — las libs nativas están presentes pero no se ha oído audio real en un dispositivo Android. Mitigación: probarlo explícitamente como criterio de aceptación.
- **Layout pensado para PC** — mover a landscape de teléfono puede revelar elementos posicionados asumiendo una resolución/aspect ratio distinta a la del jam; se ajusta minijuego por minijuego, no de golpe.
