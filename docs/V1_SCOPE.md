# WILD FRONTIER — V1 scope

## Product target
A solo, third-person, 3D stylized survival/action game set in a fictional alternate Madagascar. V1 is offline-first and deliberately compact. The architecture should leave room for future online play, but no multiplayer or online dependency is part of this milestone.

## First playable slice
- One player character, controlled directly.
- Three allied NPC companions.
- One large fortress-city hub near Tana and two small nearby outposts.
- One connected zone containing red-earth hills, a forest edge, rocky terrain, a river crossing, ruins and a few fictionalized landmarks.
- Ten enemies in the first zone.
- Fortress spaces: gate/checkpoint, central square, market, homes, barracks, training yard, armory, workshop, stables, medical room and command building.
- Repeatable solo missions: prepare at the fortress, travel into the zone, complete an objective, survive/extract, return and receive supplies/rewards.

## Non-goals for V1
No multiplayer, giant open island, complex political simulation, deep economy, railway network, large vehicle roster or final explanation of the creatures' origin. Transport is optional; keep it to a simple horse or one basic vehicle only if it does not delay the core loop.

## Technical priorities
1. Reliable third-person movement and camera.
2. Small-device performance and scalable quality settings.
3. Combat and readable enemy behaviours.
4. Companion follow/support behaviour.
5. A compact, reusable environment kit.
6. Save/load for solo progression and repeatable missions.

## Performance target
Android-first, including low-end devices. Prefer stylized meshes, controlled polygon counts, baked lighting where practical, limited real-time shadows, object pooling and conservative effects. Profile on target hardware before increasing scene complexity.

## Definition of a first playable build
The player can move around a small test area, control the camera, sprint, collide with the world, and complete a simple repeatable objective. A polished fortress and full content set come after this foundation is stable.
