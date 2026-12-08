# Contusions and blunt trauma

## Implemented controller support

`PlayerInjuryController` now combines two independent movement penalties:

- Health-related wounded/critical movement penalties.
- A temporary contusion penalty driven by normalized severity.

A contusion does not silently remove health points. It represents blunt trauma such as a fall, collision, creature strike or being knocked against a hard surface. More severe impacts can still apply normal health damage through the existing damage system.

## Calling the API

Add `PlayerInjuryController` to the player alongside its required `HealthComponent` and `ThirdPersonPlayerMotor`.

A collision/damage source can request a contusion:

```csharp
PlayerInjuryController injuries = target.GetComponent<PlayerInjuryController>();
if (injuries != null)
    injuries.ApplyContusion(0.35f, 35f);
```

Severity is normalized from 0 to 1. Duration is in seconds. Repeated impacts keep the strongest severity and extend the remaining recovery window, capped by the controller's configured maximum.

Treatment can reduce the severity:

```csharp
injuries.TreatContusion(0.4f);
```

A treatment strength of 1 clears the contusion completely. Partial treatment eases the speed penalty; it does not restore health points.

## Current impact integrations

The following damage paths now call the controller when it is present:

- Close-range hits from `BasicEnemyAI` apply a moderate contusion after health damage. Ranged enemy attacks do not create contusions.
- Offline/local-player hits routed by `ColossalSiegeImpactRouter` apply a stronger contusion scaled to the impact damage.
- `ThirdPersonPlayerMotor` detects a landing after a fall. Drops above the configured minimum apply health damage and a contusion; severity scales with drop distance and peak downward speed. Short steps and ordinary ground movement do not trigger the fall-injury path.
- `RideableTransportController` applies collision damage to living actors with a `HealthComponent` when relative impact speed exceeds its threshold. Per-victim cooldowns prevent repeated damage every physics frame. Player victims with `PlayerInjuryController` also receive a temporary contusion. The mounted rider is excluded from damage caused by their own vehicle.

The prototype player is already created with `PlayerInjuryController` by `PrototypeSceneBuilder`.

## Remaining integration boundary

Ordinary creature attacks outside the colossal impact router and environmental impacts are not yet connected. The `NetworkPlayerVitals` branch in the colossal router still applies network health damage without a replicated contusion state. Vehicle collision handling currently uses local `HealthComponent` damage and is not authoritative or synchronized for network players. Multiplayer vehicle collision authority, injury replication, medical-item inventory consumption, and treatment UI are separate tasks and must not be represented as completed by these local controllers.

## Tuning

The controller exposes a minimum movement multiplier and maximum duration. Defaults are deliberately moderate so a contusion affects mobility without immobilizing the player. Health-related and contusion penalties combine using the stronger penalty rather than multiplying together.


## Natural recovery and field treatment

Contusions now recover gradually instead of disappearing abruptly at the end of a timer. The controller reduces severity over the remaining recovery window, refreshes the movement penalty as it improves, and raises `InjuryChanged` when a contusion is applied, treated, or fully recovered.

The offline `SurvivalInventory` exposes `TryTreatContusion`:

- One medicine item reduces normalized severity by 0.65.
- One bandage reduces normalized severity by 0.30.
- Medicine is preferred when both are carried.
- The selected item is consumed only when a live contusion can actually be treated.
- Treatment does not restore health points; the separate bandage healing action remains responsible for HP recovery.

`SurvivalInventoryHUD` listens for injury changes and displays the treatment action only while the player has a contusion and carries medicine or a bandage. This is a local/offline inventory workflow; the medical inventory and injury state are not yet server-authoritative or replicated in multiplayer.

## Persistence across local sessions

The offline injury controller now saves the active contusion severity and remaining recovery duration to `PlayerPrefs`. It writes periodically while a contusion is active and also saves on treatment, recovery completion, app pause/focus loss, component disable, and application quit. On the next local session it restores the remaining injury and recalculates its gradual recovery rate. Invalid or expired saved values are discarded. This remains single-device local persistence: it is not a cloud save, character-slot system, or multiplayer-authoritative injury record.
