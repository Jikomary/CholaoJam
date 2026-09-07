# specs/ — Spec Driven Development para CholaoJam

> Antes de escribir código para una feature nueva o un cambio no trivial: primero la spec, luego el plan, luego las tareas.

## Estructura

```
specs/
├── constitution/            ← reglas estables del proyecto (cambian poco)
│   ├── mission.md           ← qué es CholaoJam y para quién
│   ├── tech-stack.md        ← stack de Unity, módulos clave y límites
│   └── roadmap.md           ← qué está hecho y qué sigue
└── features/                ← una carpeta por feature
    └── NNN-nombre-feature/
        ├── spec.md          ← qué hace + criterios de aceptación
        ├── plan.md          ← cómo se implementa en Unity/C#
        └── tasks.md         ← checklist de tareas
```

## Flujo para una feature nueva (minijuego, sistema, refactor grande)

1. Crear `features/NNN-nombre-feature/` con el siguiente número libre (`001`, `002`, …).
2. Escribir `spec.md`: qué hace desde el punto de vista del jugador, por qué, y criterios de aceptación medibles (jugables/comprobables en el Editor).
3. Escribir `plan.md`: enfoque técnico (scripts/carpetas afectados, si aplica ScriptableObject Event Channel o singleton), respetando `constitution/tech-stack.md`.
4. Desglosar en `tasks.md` y marcar el progreso.
5. Implementar, probar en Play Mode y con Test Runner si aplica lógica no trivial.
6. Actualizar `constitution/roadmap.md` (mover la feature a "Hecho").

> La constitución manda: si una feature choca con `mission.md` o `tech-stack.md`, se replantea la feature, no la constitución.

## Nota sobre el trabajo previo

Las features implementadas antes de adoptar este flujo (loop principal, minijuegos existentes, UI, audio) no tienen carpeta propia — están resumidas en `constitution/roadmap.md` bajo "Hecho (antes de SDD)". A partir de ahora, toda feature nueva pasa por este proceso.
