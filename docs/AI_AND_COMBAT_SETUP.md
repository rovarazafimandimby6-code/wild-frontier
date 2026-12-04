# First AI and combat setup

These scripts are a small foundation for the first playable zone, not a finished combat system.

## Health
- Add `HealthComponent` to the player and creature prefabs.
- Keep `Destroy On Death` disabled for the player.
- For creatures, enable it only if immediate removal is acceptable; otherwise add a death state and animation first.
- Subscribe UI health bars to `HealthChanged` and handle `Died` for respawn or game-over flow.

## Creature
- Bake a NavMesh for the walkable test area.
- Add `NavMeshAgent`, a collider, `HealthComponent` and `CreatureChaseAI` to the creature prefab.
- Assign the player Transform and the player's HealthComponent.
- Tune agent radius, height, speed and acceleration to match the creature.
- Ensure the NavMesh includes walkable ground and excludes walls.

The first behaviour is intentionally simple: idle outside detection range, chase when the player is detected, and apply melee damage at close range with a cooldown. Add telegraphed attacks, hit reactions, stagger and varied creature tactics after this loop is tested.

## Companions
- Add a baked NavMesh and a `NavMeshAgent` to each companion.
- Add `CompanionFollowAI` and assign the player as leader.
- Give each companion a different formation offset:
  - Companion 1: (-1.5, 0, -1.8)
  - Companion 2: (1.5, 0, -2.2)
  - Companion 3: (0, 0, -3.4)
- Tune agent speed, radius and stopping distance. Confirm the offsets remain navigable around doors and narrow passages.

## Current limitations
- No attack animations, hitboxes, blocking, stamina, loot, path recovery or squad commands yet.
- NavMesh must be baked for each test scene.
- AI has not yet been compiled or profiled in Unity or on Android.
