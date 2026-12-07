# WILD FRONTIER — Online multiplayer integration

## Implemented in the development branch

Package pins target the existing Unity 2022.3.20f1 editor: NGO 1.8.1, Unity Transport 1.4.1, Authentication 2.7.4, Core 1.12.5 and Relay 1.0.5.

- Unity Netcode for GameObjects and Unity Transport dependencies are added to the Unity 2022.3 project.
- Unity Authentication anonymous sign-in and Unity Relay allocation/join-code flow are implemented.
- The home menu exposes an online panel with **Create a game**, **Join**, invitation-code display and one-tap code copying.
- The session controller creates the NetworkManager only after the player chooses online play; solo mode does not initialize Unity Services.
- The scene builder generates a Resources network-player prefab with the existing survival-character visual, NetworkObject and owner-authoritative ClientNetworkTransform.
- Each local offline-compatible player controller is bridged to its own network player object. Other participants receive the moving remote avatar.
- Survivor health is stored in a server-written NetworkVariable. The owner initializes its spawn health once; subsequent damage and healing are sent as bounded, rate-limited requests and applied by the host. Local HealthComponent damage/healing routes through this bridge while online.
- Server-written NetworkVariables now also replicate hunger and thirst snapshots. Owner snapshots are bounded to 20 points per update and rate-limited; local needs simulation and starvation/dehydration damage are still client-side, so this is not yet authoritative survival simulation.
- The network session is limited to eight participants.
- Opening the pause menu online does not set the global time scale to zero; it only clears the local movement input so the shared simulation can continue.
- If a joining client loses its host connection, the network manager shuts down and the saved solo position/rotation/health are restored.
- Local offline position/health saving is suppressed while a network session is active. Leaving the session restores the in-memory solo position, rotation and living health captured before connecting, without overwriting the solo save.

## Unity Dashboard setup required

1. Open the project in Unity Editor 2022.3.20f1.
2. Open Edit → Project Settings → Services and link/create the Unity Cloud project.
3. In Unity Dashboard, enable Authentication and Relay for that project.
4. Use the same linked Unity project when building all clients.
5. Open Wild Frontier → Build First Playable Test Scene once. This generates Assets/Resources/WildFrontierNetworkPlayer.prefab and its persistent material assets.
6. Wait for Package Manager to resolve the added packages, then check the Unity Console for compile errors.

No project ID, service secret, or user credential is embedded in the repository. Anonymous Authentication is used by the runtime code.

## Current multiplayer boundary

This is a host-client Relay layer for small co-op sessions, not a dedicated server or a completed authoritative survival server. If the host disconnects, the session ends; host migration is not implemented.

Currently replicated:
- Session creation/join via Relay join code.
- Player avatar position and rotation (owner-authoritative; not yet protected by server-side movement validation).
- Player health value (server-written NetworkVariable; initial owner health is accepted once, then bounded damage/healing requests are applied by the host).
- Hunger and thirst snapshots (server-written NetworkVariables; values are still simulated locally by each owning client and relayed as bounded snapshots).

Not yet replicated or server-authoritative:
- Injuries, stamina, authoritative hunger/thirst drain, starvation/dehydration damage and inventory.
- Server-validated weapon hit detection, attack ownership, damage source/range/line-of-sight checks, injury effects, and authoritative respawn/spawn-point handling. The current host damage RPC accepts bounded requests but does not yet verify the originating hit or damage source; it is not a complete anti-cheat system.
- Creatures, raiders, companions and their AI.
- Loot caches, pickups, crafting, campfires, tents and fortress stockpiles.
- Vehicles, world interactions, construction, day/night and world events.
- Persistent shared world state, anti-cheat validation and reconnect recovery.

Until these systems are migrated, players should treat the online mode as a connectivity/avatar synchronization test. The offline mode remains the complete gameplay path and keeps its local save.

## Required acceptance tests

- Two Android devices on different networks can create/join the same Relay session.
- A third device can join; the ninth participant is rejected by the configured capacity.
- Each participant sees all other survivor avatars move without seeing their own duplicate proxy.
- Disconnecting one client leaves the host and remaining clients usable.
- Leaving an online session and returning to solo restores the offline save unchanged.
- Test poor latency, packet loss, background/resume, host termination and Relay allocation expiry.
- Run a Unity Editor compile, Android development build and on-device tests before promoting this mode.

## Important limitation

The repository change cannot create or link a Unity Cloud project on the user's behalf. Relay host/join will fail until the Dashboard setup above is completed. No successful Unity compilation or Android multiplayer test is claimed by this integration commit.
