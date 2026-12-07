# Open-world atmosphere

The playable scene now includes a lightweight runtime atmosphere controller.

## Runtime behavior

- Day/night cycle: one complete cycle takes 12 minutes by default.
- Weather states: clear, overcast, rain, and mist.
- Weather changes approximately every 105 seconds, with a small random variation.
- Fog color and density, wind strength, and sunlight intensity transition smoothly.
- Rain uses one particle system parented to the player so its emitter remains nearby.
- Rain is capped at 420 live particles to keep the effect bounded on mobile hardware.
- The weather controller uses scaled game time, so it pauses with the game's pause/map time scale.

## Scene integration

The scene builder attaches `FrontierAtmosphereController` to the Player root and connects it to the directional light named `Sun Light` and the wind zone named `Wilderness Wind - Ambient`.

The scene validator now requires this component on the Player.

## Current limits

This is a first runtime pass. It does not yet include thunder audio, lightning, wet-surface shaders, puddle accumulation, snow, or weather-dependent AI/navigation. Visual quality and frame time still need to be checked in Unity on a low-end Android device.
