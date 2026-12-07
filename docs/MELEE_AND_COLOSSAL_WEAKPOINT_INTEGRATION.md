# Melee and colossal weak-point integration

## Implemented

- `PlayerCombatController.TryAttack()` now includes trigger colliders in its melee overlap query so weak-point hitboxes can be detected.
- The closest valid target in front of the survivor is selected between an ordinary `BasicEnemyAI` target and a `ColossalWeakPointHitbox`.
- A colossal weak-point hit calls `ColossalWeakPointHitbox.ApplyHit`, which forwards the hit to `ColossalCreatureCombat.ReceiveHit`.
- The new `SurvivorProgression.DamageMultiplier` now scales melee damage. The older `FrontierCharacterProgression.MeleeDamageMultiplier` remains supported when that component is also present.
- Existing line-of-sight checks remain in place for ordinary enemies; weak-point hits also use a ray check to avoid striking through an obstruction.

## Scene setup

1. Add `PlayerCombatController` to the survivor root alongside `HealthComponent`.
2. Put `ColossalCreatureCombat` on each colossal creature root.
3. Add a collider and `ColossalWeakPointHitbox` to each intended weak point (head, eyes, joints, limbs, or exposed core).
4. Ensure the weak-point collider is a trigger. The component enforces this at runtime.
5. Assign the creature root reference if automatic parent lookup is not appropriate.
6. Configure the weak-point type and damage scale separately for each collider.

## Current limitations

- This is a local/offline combat integration. `ColossalCreatureCombat` and weak-point health are not yet server-authoritative or replicated through Netcode for GameObjects.
- Player melee input/UI must still call `TryAttack()`.
- The attack is a short-range melee sweep, not a dedicated anti-colossal weapon system. Ranged weapons, grappling traversal, coordinated weak-point attacks, and finishing moves remain separate work.
- No Unity compilation, scene validation, Android build, or multiplayer test was run for this change.
