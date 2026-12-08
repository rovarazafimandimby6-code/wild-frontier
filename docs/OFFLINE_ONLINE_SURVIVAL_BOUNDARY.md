# Offline survival state and online-session boundary

## Local/offline behavior

The prototype's hunger and thirst loop remains a local survival simulation. It drains needs over time, applies starvation/dehydration damage after its grace period, consumes carried food and water, and persists hunger, thirst, and the critical timer locally.

## Online safety boundary

Until needs have server-authoritative NetworkVariables and validated food/water requests, `NetworkSessionController` freezes the local `SurvivalNeedsController` when a host or client session begins. It captures the current solo hunger, thirst, and critical timer in memory, blocks local eating/drinking/restoration, and skips local drain and starvation damage. On leaving, losing connection, failing to join/start, or destroying the session controller, it restores the solo snapshot and refreshes the HUD.

This is an isolation measure, not multiplayer survival gameplay. Hunger, thirst, food consumption, dehydration/starvation damage, and inventory are not yet synchronized or authoritative on the host. The online HUD may still display the local snapshot; no shared needs values should be inferred from it.

## Verification boundary

The changes were source-reviewed and structurally checked. They have not yet been compiled in Unity or exercised in a real Relay host/client session. Server-side needs replication and inventory transactions remain required before online survival can be considered complete.
