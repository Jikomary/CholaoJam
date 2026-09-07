# 001 · Port a Android

**Estado:** propuesta

## Qué hace

Permite jugar CholaoJam completo en un teléfono Android, en orientación horizontal (landscape), con controles táctiles (botones en pantalla) equivalentes a los controles de teclado/mouse actuales, manteniendo el mismo loop de juego, minijuegos, contenido y audio. El resultado final apunta a publicarse en Google Play.

## Por qué

El juego se desarrolló para teclado/mouse durante el jam. Portarlo a Android y publicarlo en Play Store amplía el público más allá de quienes puedan correr el ejecutable de PC.

## Criterios de aceptación

**Jugabilidad táctil**
- [ ] Fruta: el corte (hoy tecla `Space`) se dispara con un botón "Cortar" visible en pantalla.
- [ ] Limón: el mash alternado (hoy teclas `A`/`D`) se reemplaza por dos botones visibles (izquierda/derecha) que se pulsan de forma alternada.
- [ ] Lechera: el arrastre del vaso (hoy `Mouse.current`) funciona arrastrando el dedo sobre la pantalla.
- [ ] Ice/Güiro y Sirope: la interacción de mantener presionado (hoy tecla mantenida) funciona con un botón visible que se mantiene presionado con el dedo.
- [ ] Ningún minijuego depende de `Keyboard.current` ni `Mouse.current` para completarse en el build de Android (se permite mantener el soporte de teclado/mouse en paralelo para poder seguir probando en el Editor).

**Presentación**
- [ ] El juego corre fijo en landscape (`defaultScreenOrientation` ajustado; se quita la autorotación libre en las 4 direcciones).
- [ ] La UI (menú, diálogos, instrucciones, botones táctiles nuevos) es legible y tocable en al menos una resolución de teléfono común en landscape (ej. 2400×1080, ~19.5:9), sin elementos cortados por notch/barra de estado (Safe Area).
- [ ] Los botones táctiles nuevos no tapan información visual importante del minijuego (barra de corte, medidor, etc.).

**Audio y rendimiento**
- [ ] Música y SFX (FMOD) suenan correctamente en el dispositivo Android físico de prueba.
- [ ] Framerate estable (sin caídas perceptibles) en los 5 minijuegos en el dispositivo de prueba.

**Build y publicación en Google Play**
- [ ] `applicationIdentifier` de Android definido con el package name real a publicar (hoy vacío/genérico).
- [ ] `AndroidTargetSdkVersion` apunta a una versión vigente según los requisitos actuales de Google Play (a confirmar en Play Console al momento de publicar).
- [ ] Se genera un Android App Bundle (`.aab`) firmado, formato exigido por Play Store para apps nuevas (no un `.apk` suelto).
- [ ] Ícono de la app en formato adaptativo (adaptive icon) de Android.
- [ ] Ficha básica de Play Store (título, descripción corta/larga, capturas, clasificación de contenido) — contenido a preparar, no necesariamente texto final en esta feature.

## Fuera de alcance

- Redactar/enviar la ficha final de Play Store y pasar por el proceso de revisión de Google — esta feature deja el build listo para publicar, no gestiona la publicación en sí.
- Soporte de mando/gamepad en Android.
- Guardado de progreso, analíticas o monetización — no existen hoy en PC y no se agregan como parte de este port.
- Optimizar para dispositivos de gama muy baja más allá de correr de forma estable en el dispositivo físico de prueba disponible.
- Rehacer el balance de recetas/minijuegos — el port es de plataforma e input, no de gameplay.
