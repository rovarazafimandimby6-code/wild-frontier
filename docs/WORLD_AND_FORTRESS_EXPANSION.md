# Grand fortress and Madagascar highland expansion

## Scene generation

The Unity Editor menu action `Wild Frontier/Build First Playable Test Scene` now calls two additional world-generation passes from `PrototypeSceneBuilder`:

- `CreateGrandFortressOuterWorks`: adds a second defensive perimeter around the original inner keep, extending south far enough to enclose the Rova and Lake Anosy landmark district, a reinforced outer gate and laterite approach, stone curtain walls with repairable health, parapet merlons, rampart walkways, five bastions, and a larger command/service quarter.
- `CreateMadagascarHighlandLandscapeExpansion`: adds irrigated rice terraces, laterite embankments and roads, exposed granite boulder fields, highland homesteads with red-brick/tiled-roof silhouettes, ravinala trees, and eroded gullies inspired by Madagascar's central plateau.

## Gameplay intent

The outer curtain walls and bastions use `FortressDefenseStructure`, so they participate in the existing local structure-damage/repair path. The inner keep remains inside the larger protected district. The outer gate leaves are separate damageable objects; their opening animation is not yet wired to `FortressGateController`.

The landscape pass is deliberately placed beyond the central courtyard and existing Rova/Lake Anosy landmark cluster. It is intended to make the central plateau feel geographically Malagasy rather than a generic flat arena.

## Verification boundary

The source changes were committed to branch `dev` and structurally reviewed. The generated Unity scene has not been rebuilt or visually inspected in Unity in this work session. Collision, pathfinding, performance on low-memory Android devices, and the exact visual scale must still be checked in an Editor build and on device. Decorative scenery created through `CreateBodyPart` has no collider; fortress wall and gate blocks retain primitive colliders.
