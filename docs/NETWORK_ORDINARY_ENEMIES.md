# Networked ordinary enemies

## Component contract

For each ordinary enemy prefab intended for multiplayer, add:
- `NetworkObject`
- `NetworkTransform` configured for server authority (the server runs the AI and owns movement)
- `CharacterController`
- `HealthComponent`
- `BasicEnemyAI`
- `NetworkBasicEnemyCombat`

Register the prefab in the active `NetworkManager` Network Prefabs list. Spawn it with `NetworkObject.Spawn()` from the server only. Do not instantiate a network enemy independently on each client.

## Runtime ownership

- The server keeps `BasicEnemyAI` enabled; clients disable it on network spawn.
- The server simulates enemy health and publishes health changes.
- Client melee requests are checked against the sender's player object, range, facing, line of sight, and per-client cooldown before damage is applied.
- The damage request is capped at 100. Server-side game balance should still be tuned with real playtests.
- The server-authoritative NetworkTransform is required so clients see the server's enemy position.

## Integration status and limitations

This component is an integration building block; it does not automatically convert the existing offline scene enemies into network-spawned prefabs. The scene builder still creates local enemies. A host-side spawn registry/factory and prefab registration must be wired before ordinary enemies appear in a multiplayer session.

Owner-authoritative player movement can still be manipulated by a modified client. This is not a complete anti-cheat solution. Enemy drops, loot ownership, AI target selection for all player/fortress cases, despawn/reward deduplication, and persistent world state still need server-authoritative implementations.

No Unity Editor compile, multiplayer session, or Android build is asserted by this change.
