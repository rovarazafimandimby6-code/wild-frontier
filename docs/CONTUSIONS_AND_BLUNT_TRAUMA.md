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

## Important integration boundary

This commit adds the injury model and callable API. It does **not** automatically classify every fall, vehicle collision or creature attack as a contusion. Those sources must call `ApplyContusion` after their own impact validation. Bandage/medical-item inventory consumption and multiplayer replication are also separate integration tasks and must not be represented as completed by this controller alone.

## Tuning

The controller exposes a minimum movement multiplier and maximum duration. Defaults are deliberately moderate so a contusion affects mobility without immobilizing the player. Health-related and contusion penalties combine using the stronger penalty rather than multiplying together.
