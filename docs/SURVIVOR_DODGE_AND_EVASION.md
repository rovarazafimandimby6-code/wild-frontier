# Survivor dodge and evasion

## Component setup
Attach `SurvivorDodgeController` to the player object alongside `CharacterController`, `ThirdPersonPlayerMotor`, and `HealthComponent`.

Call `TryDodge()` from the mobile dodge button or input adapter. Default behavior:
- Camera-relative dodge using current movement input; backward dodge when idle.
- 22 stamina cost, consumed from the existing motor stamina pool.
- 3.2 metre burst over 0.22 seconds.
- 0.18 second local damage-immunity window.
- 1.15 second cooldown.

## Integration status and limitations
- The input/UI layer must call `TryDodge()`; this change does not create a HUD button.
- The burst uses `CharacterController.Move`; no dedicated dodge animation or camera impulse is included.
- Tune distance and duration against the final character controller and animation set.
- The invulnerability flag is local only. Online damage must be checked by the host and the dodge window must be replicated or server-validated before it can protect a remote player.
- No Unity compilation, device test, or multiplayer playtest was run.