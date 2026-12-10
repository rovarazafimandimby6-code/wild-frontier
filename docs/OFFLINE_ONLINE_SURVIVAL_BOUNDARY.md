# Offline survival state and online-session boundary

## Local/offline behavior

The prototype's hunger and thirst loop remains a local survival simulation. It drains needs over time, applies starvation/dehydration damage after its grace period, consumes carried food and water, and persists hunger, thirst, and the critical timer locally.

## Online safety boundary

Until needs have server-authoritative NetworkVariables and validated food/water requests, `NetworkSessionController` freezes the local `SurvivalNeedsController`, `SurvivalConditionController`, and `SurvivalExposureController`, and locks local `SurvivalInventory` mutations when a host or client session begins. It captures solo hunger, thirst, critical timer, fatigue, and wetness in memory; blocks local eating/drinking/restoration and inventory additions, consumption, crafting, backpack upgrades, healing, and contusion treatment; and skips local need drain, starvation/dehydration damage, fatigue accumulation, wetness changes, and exposure damage. On leaving, losing connection, failing to join/start, or destroying the session controller, it restores the solo snapshots and refreshes the relevant HUDs.

This is an isolation measure, not multiplayer survival gameplay. Hunger, thirst, fatigue, wetness, food consumption, dehydration/starvation damage, weather exposure damage, and inventory are not yet synchronized or authoritative on the host. The inventory lock is deliberately fail-closed: pickups, loot grants, crafting, and healing that call the local inventory API are refused online rather than silently writing to the solo PlayerPrefs save. A server-owned inventory with validated request/response transactions is still required. The online HUD may still display the local snapshot; no shared needs values should be inferred from it. Fortress stock collection, structure repairs/upgrades, and watchtower ammunition purchases are also refused while `NetworkManager` is listening. Local fortress structure damage is also blocked during a listening network session because wall/tower health, destruction, rubble and repair state do not yet use server-authoritative replicated state. This prevents local `PlayerPrefs` stock and fortification levels from diverging between peers. The fortress infirmary interaction likewise refuses treatment online until wounds and inventory transactions are server-authoritative.

## Verification boundary

The changes were source-reviewed and structurally checked. They have not yet been compiled in Unity or exercised in a real Relay host/client session. Server-side needs replication and inventory transactions remain required before online survival can be considered complete.
