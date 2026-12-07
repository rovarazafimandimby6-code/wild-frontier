# Colossal siege impact routing

## SNK-inspired gameplay intent
Wild Frontier uses its own Malagasy post-catastrophe setting while pursuing the tension of a fortified population under threat: gates and defensive structures can be damaged, alarms matter, and a giant's attack can force players to defend the perimeter rather than simply trade damage in an arena.

## New impact router
Attach `ColossalSiegeImpactRouter` to the same root GameObject as `ColossalAttackPatternController` on a colossal creature.
- Impacts against `FortressDefenseStructure` apply structure damage (default multiplier 1.8). Existing structure persistence, destruction, rubble and repair systems handle the result.
- Impacts against a network player use `NetworkPlayerVitals.ApplyServerDamage` on the server only.
- Impacts against an offline player use `HealthComponent.ApplyDamage`.
- Online clients do not independently resolve colossal attack impacts.

## Host-authority boundary
`NetworkPlayerVitals.ApplyServerDamage` is a host-only entry point and still uses the server-side request rate limit and initialized-health gate. This is a safer world-threat damage path, but it is not a complete anti-cheat or authoritative AI simulation. The colossal AI/attack controller itself must still be configured to run on the server in multiplayer; remote clients should receive replicated attack telegraphs/animation rather than running their own damage simulation.

## Scene setup checklist
1. Add `ColossalAttackPatternController` to the colossal creature root.
2. Add `ColossalSiegeImpactRouter` to that same root.
3. Set the attack controller's target layers to include player hitboxes and fortress structure colliders, while excluding scenery layers that should not receive damage.
4. Confirm each gate/wall segment has `FortressDefenseStructure` and a solid collider.
5. In multiplayer, ensure the colossal creature's AI and attack controller execute only on the host/server.

No Unity compile, scene test, Android test or multiplayer session was run for this commit.
- Important multiplayer limitation: `FortressDefenseStructure` currently stores health locally with PlayerPrefs and is not a `NetworkBehaviour`. The router applies the impact on the host, but wall/gate health, destruction visuals, rubble and repairs are not yet replicated to remote clients. Treat synchronized fortress damage as unfinished until that structure state is moved to server-owned NetworkVariables/RPCs and persistent server storage.
