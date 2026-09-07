# Roadmap

_Orden y estado de las features. Cada entrada nueva apunta a su carpeta en `features/`._

## Hecho ✅ (antes de adoptar specs/)

_Implementado antes de este flujo — sin carpeta propia en `features/`, resumido aquí._

- **Loop principal** — menú → secuencia de clientes → minijuego → evaluación → reacción del cliente.
- **Minijuegos** — Fruta, Ice (güiro), Lechera, Limón, Sirope, cada uno con su controller propio.
- **Estado y evaluación del cholado** — `CholadoGameState` compara receta ideal del cliente vs. selección del jugador vs. resultado del minijuego (Bad/Ok/Perfect).
- **Perfiles de cliente** — `ClientProfile` como ScriptableObject; clientes actuales: Juancho, Luisa, Doña Marta.
- **UI de soporte** — menú principal, diálogos, instrucciones de minijuego, tutorial, créditos, control de volumen, cortina de transición entre escenas.
- **Audio** — música y SFX vía FMOD.

## Siguiente 🔜

3. **001 · Port a Android** — jugar CholaoJam en teléfono Android (landscape, controles táctiles con botones visibles) con build listo para Google Play. Ver `features/001-port-android/`.

## Backlog / ideas 💡

_Sin comprometer. Añadir aquí cuando surjan ideas que respeten `mission.md`._

> Cada feature nueva se crea como `features/NNN-nombre-feature/` con `spec.md`, `plan.md` y `tasks.md` antes de tocar código.
