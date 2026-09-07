# Misión

## Qué construimos

CholaoJam es un juego 2D de atención al cliente: el jugador prepara "cholado" (postre colombiano de hielo raspado con frutas, lechera, limón y sirope) para una fila de clientes, cada uno con su receta ideal y su propia personalidad.

1. **Secuencia de clientes** — cada cliente llega, pide su cholado y espera un resultado.
2. **Minijuegos de preparación** — cortar fruta, raspar hielo (güiro), servir lechera, exprimir limón, aplicar sirope; cada uno produce un resultado en la escala Bajo/Medio/Alto.
3. **Evaluación y reacción** — se compara la receta ideal del cliente contra lo preparado; el cliente reacciona con diálogo y sprite propios (Bad/Ok/Perfect).

## Para quién

- Jugadores de un game jam que buscan partidas cortas, con humor y sabor local colombiano.
- El equipo del proyecto (repo compartido en GitHub, `Jikomary/CholaoJam`), que necesita poder añadir minijuegos y clientes nuevos sin reescribir el core.

## Principios

- **Minijuegos modulares** — cada minijuego vive en su propia carpeta y expone un resultado simple (0/1/2) a `CholadoGameState`; añadir uno nuevo no debe tocar los demás.
- **Sabor y humor locales por delante** — diálogos, nombres y reacciones en español colombiano son parte del producto, no un detalle de implementación.
- **Alcance de jam** — sesiones de juego cortas; se prioriza el *feel* de cada minijuego sobre sistemas profundos o rejugabilidad a largo plazo.
- **Datos de cliente como contenido, no como código** — perfiles de cliente (`ClientProfile`) son ScriptableObjects editables sin tocar scripts.

## Qué NO es

- No es un simulador de cocina realista ni tiene gestión de inventario/economía compleja.
- No es multijugador ni tiene backend/online.
- No genera contenido proceduralmente: clientes y minijuegos se diseñan a mano.
