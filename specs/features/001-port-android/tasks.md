# 001 · Port a Android — Tareas

## Setup de plataforma

- [x] Definir `applicationIdentifier` de Android (`com.archives.cholao`) en `ProjectSettings/ProjectSettings.asset`.
- [x] Fijar orientación landscape (autorotate portrait/portrait-upside-down desactivado; landscape left/right activo) en `ProjectSettings/ProjectSettings.asset`.
- [x] Cambiar Build Target a Android en Build Settings — hecho por el usuario en el Editor.
- [x] `AndroidTargetSdkVersion` fijado en `36` (Android 16) — requisito vigente de Google Play para apps nuevas desde el 31 de agosto de 2026 (con extensión posible hasta el 1 de noviembre). Unity 6000.3.20f1 ya trae instalado el SDK de Android 36.
- [x] Confirmado por el usuario en Player Settings: Scripting Backend en IL2CPP, Target Architectures en ARM64.
- [x] Upload key generada por el usuario con `keytool` y guardada en `~/keystores/cholao-upload-key.jks` (fuera del repo, confirmada su existencia). Contraseñas guardadas por el usuario en su gestor de contraseñas. Play App Signing es obligatorio para apps nuevas: Google gestiona la clave de firma real, esta upload key solo firma el `.aab` antes de subirlo.

## Input táctil por minijuego

_Código listo, y botones ya insertados directamente en los archivos `.unity` (Unity estaba cerrado; ver nota de verificación abajo). Faltan reposicionar/testear en el Editor._

- [x] **Fruta** — `FruitMiniGameController.TriggerCut()` público. Botón "Cortar" (`BtnCortar`) agregado en `Fruta.unity`, colgado del Canvas raíz, `OnClick → TriggerCut()`.
- [x] **Limón** — `LemonMiniGameController.TapLeft()`/`TapRight()` públicos, con guarda de turno; corregido el bug del timer congelado sin teclado físico. Botones "Izquierda"/"Derecha" (`BtnIzquierda`/`BtnDerecha`) agregados en `Limón.unity`, `OnClick → TapLeft()` / `TapRight()`.
- [x] **Lechera** — `CupMouseMover` migrado de `Mouse.current` a `Pointer.current` (cubre mouse y touch con el mismo código, sin rama por plataforma). No necesita botón nuevo.
- [x] **Ice/Güiro** — localizado: el "mantener" real es `Keyboard.current.spaceKey` en `IceMiniGameController.Update()` (no una acción de Input Actions independiente); `Guiro`/`Ice` reaccionan vía `PlayerInput` a la acción `Jump` (bindeada a Space), gatillada por `IceMiniGameController.MachineInputEnabled`. Se agregaron `OnTouchHoldStart()`/`OnTouchHoldEnd()` (llaman a `PressStart()`/`PressRelease()` y a los nuevos `Guiro.SetHeld()`/`Ice.SetHeld()`). Botón "Mantener" (`BtnMantener`) agregado en `Hielo.unity` con componente `EventTrigger` (`PointerDown → OnTouchHoldStart()`, `PointerUp → OnTouchHoldEnd()`). Bug latente corregido: sin teclado físico, `Update()` se salía antes de tiempo y el minijuego quedaba congelado tras elegir dificultad.
- [x] **Sirope** — mismo patrón: `PressStart()`/`PressRelease()`/`OnTouchHoldStart()`/`OnTouchHoldEnd()` en `SiropeMiniGameController`; mismo bug corregido. Botón "Mantener" (`BtnMantener`) agregado en `Sirope.unity` con `EventTrigger` igual que Hielo.

### Botón de cerrar instrucciones + revelado de controles

`MinigameInstructionsController` (el "portapapeles" que aparece al inicio de Fruta, Hielo y Sirope; Limón y Lechera no lo usan) se cerraba solo con una tecla. Se agregó:

- [x] `MinigameInstructionsController.cs`: campo `closeButton`; al cerrar las instrucciones (`HidePanel`) se oculta el botón de cerrar y aparece el `selectionPanel` (menú de dificultad).
- [x] Botón "Cerrar" (`BtnCerrarInstrucciones`) agregado en `Fruta.unity`, `Hielo.unity` y `Sirope.unity`, `OnClick → MinigameInstructionsController.OnPressClose()` (método que ya existía en el script, sin usar).
- [x] **Corrección de UX (reportada por el usuario):** el botón de Cortar/Mantener aparecía junto con el menú de dificultad, antes de elegirla — confuso y prematuro. Ahora `cutButton`/`holdButton` los revela el propio `FruitMiniGameController`/`IceMiniGameController`/`SiropeMiniGameController` justo al elegir dificultad (`SetSeleccion()`/`SetDifficulty()`), no `MinigameInstructionsController`. Flujo correcto: cerrar instrucciones → aparece menú de dificultad → elegir dificultad → aparece Cortar/Mantener.
- [x] `BtnCortar` (Fruta) y `BtnMantener` (Hielo, Sirope) arrancan **inactivos** (`m_IsActive: 0`) y se activan solo al elegir dificultad.

### Portapapeles del inicio (CristoRey / TutorialController)

Aparte del portapapeles por minijuego, `Assets/Scenes/Interfaz/CristoRey.unity` tiene el tutorial de inicio (`TutorialController`, `toggleKey: 23` = `Key.I` — confirmado, es justo la tecla mencionada). Solo tenía botones de navegación de página (`leftButton`/`rightButton`), sin botón de cierre.

- [x] Botón "Cerrar" (`BtnCerrarTutorial`) agregado en `CristoRey.unity`, colgado del Canvas de la escena; `OnClick → TutorialController.HideTutorial()`.
- [x] `TutorialController.cs`: campo `closeButton` — se oculta al cerrar el tutorial y reaparece si se reabre con la tecla I.
- [x] **Verificado en el Editor por el usuario: el botón aparece y funciona correctamente.**
- [ ] Ajustar estilo visual del botón (posición ya corregida; falta que combine con el arte del resto del juego).

> **Lección aprendida (aplica a cualquier escena futura):** el primer intento parenteó el botón bajo `tutorialPanel`, que es un objeto **"stripped"** (parte de una instancia de prefab anidada). Unity no pudo resolver ese `m_Father` al abrir la escena y lo convirtió silenciosamente en objeto raíz fuera de cualquier Canvas — el botón existía pero no renderizaba nada. Un GameObject nuevo agregado por edición directa de YAML solo debe parentarse a objetos **planos** (`--- !u!224 &X` sin sufijo `stripped`), nunca a un `RectTransform`/`Transform` marcado `stripped`. Antes de parentar algo nuevo bajo un objeto existente, verificar con `grep "^--- !u!224 &<fileID>"` que el documento no diga `stripped`.

### Verificación en Editor — completada

- [x] `CristoRey`, `Fruta`, `Limón`, `Hielo`, `Sirope` abiertas en Unity y probadas en Play Mode — confirmado por el usuario que los botones aparecen bien anidados bajo su Canvas y funcionan (incluyendo el orden correcto: instrucciones → dificultad → Cortar/Mantener).
- [ ] Reposicionar/redimensionar los botones (se colocaron con una posición genérica, no ajustada al layout real de cada minijuego) para que no tapen la barra de corte / medidor / aguja.
- [ ] Ajustar estilo visual de los botones (hoy usan el mismo sprite y texto negro por defecto; no coinciden con el arte del resto del juego).
- [ ] Nota: `MinigameInstructionsController.closeButton` fue removido del script (cambio externo, no revertido) — el botón "Cerrar" de instrucciones queda visible tras cerrarse (inofensivo, sin función). Decidir si se quiere volver a ocultar.

## UI y presentación

- [ ] Revisar Canvas Scaler de cada escena de minijuego/menú para landscape de teléfono (ej. referencia 1920×1080).
- [ ] Reubicar los botones táctiles nuevos para que no tapen barra de corte / medidor / vaso / aguja de cada minijuego.
- [ ] Verificar Safe Area (notch, barra de estado/gestos) en el dispositivo físico de prueba.
- [x] Ícono adaptativo configurado en Player Settings — placeholder armado con sprites existentes del juego (`Assets/Icon/AppIcon_Foreground.png` + `AppIcon_Background.png`, cono de sirope rojo con manzana/piña sobre fondo celeste). Pendiente de revisión de un artista para la versión final.

## Urgente — evitar cierre de cuenta de Google Play (deadline 7 sept 2026)

La cuenta de Play Console del usuario está marcada por inactividad (creada hace +1 año, nunca envió una app a revisión) — Google la cierra si no se cumplen 2 cosas antes del 7 de septiembre: verificar email/teléfono, y subir un build a cualquier track (Internal Testing sirve, no requiere publicación pública ni juego terminado).

- [ ] Verificar email y teléfono en Play Console → Account details (lo hace el usuario).
- [ ] Crear la app "CholaoJam" en Play Console (lo hace el usuario).
- [x] Configurar Custom Keystore en Player Settings → Publishing Settings con `~/keystores/cholao-upload-key.jks` / alias `cholao-upload`.
- [ ] Generar el `.aab` firmado (Build Settings → "Build App Bundle (Google Play)" → Build) — en curso.
- [ ] Subir el `.aab` a Internal Testing en Play Console y completar los formularios que pida (clasificación de contenido, público objetivo, etc. — mínimos necesarios, no la ficha final).

> Esto tiene prioridad sobre el resto del checklist de UI/pulido mientras no pase el 7 de septiembre.

## Validación

- [ ] Instalar un `.apk` de desarrollo en el dispositivo Android físico y jugar el loop completo (menú → 5 clientes → 5 minijuegos → evaluación).
- [ ] Confirmar que ningún minijuego requiere teclado/mouse para completarse en el dispositivo.
- [ ] Confirmar que música y SFX (FMOD) suenan correctamente en el dispositivo.
- [ ] Confirmar framerate estable en los 5 minijuegos en el dispositivo.
- [ ] Generar el `.aab` firmado de release con el keystore definido.

## Cierre

- [ ] Validar contra los criterios de aceptación de `spec.md`.
- [ ] Preparar placeholders de ficha de Play Store (título, descripción, capturas) — contenido final queda fuera de esta feature.
- [ ] Mover esta feature a "Hecho" en `../../constitution/roadmap.md`.

## Mantenimiento (checklist recurrente)

- [ ] Cada vez que se agregue un minijuego nuevo tras este port, incluir su input táctil (botón visible) desde el inicio, no como tarea aparte.
