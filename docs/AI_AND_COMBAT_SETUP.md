# First AI and combat setup

These scripts are a lightweight foundation for the first offline test zone. The active prototype AI uses CharacterController movement; it does not require a baked NavMesh.

## Health
- Add HealthComponent to the player and creatures.
- Keep Destroy On Death disabled for the player.
- The player uses PlayerRespawnController to return to the spawn point after defeat.
- Creatures use BasicEnemyAI and remove themselves after their death state.

## Creatures
- Add a CharacterController, HealthComponent and BasicEnemyAI to each creature.
- Configure detection range, field of view, patrol radius, movement speed and attack values.
- BasicEnemyAI handles patrol, player detection, pursuit, return-to-home, attack windup and death.
- Enemy targeting is registered centrally so companions do not repeatedly search the whole scene.

## Companions
- Add a CharacterController and CompanionFollowerAI to each companion.
- Call Configure(playerTransform, slot) with a slot from 0 to 2.
- Companions follow the player in formation, assist against nearby living enemies and check line of sight before applying melee damage.

## Optional legacy navigation scripts
Assets/WildFrontier/Scripts/AI/CompanionFollowAI.cs and CreatureChaseAI.cs use NavMeshAgent. They are not attached by the current prototype scene builder. Do not add them to the active scene unless a NavMesh has been baked and their movement has been tested separately.

## Current limitations
- Companion movement is direct CharacterController movement; it does not yet route around walls or complex obstacles.
- Companions have no independent health/death system.
- No final attack animations, loot, blocking, stamina or squad commands.
- AI has not yet been compiled or profiled in Unity or on Android.