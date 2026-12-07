# RPG, roleplay and thriller narrative

## Chapter I — Frequency 17.04

The first offline story chapter is built around six exploration clues and a final return to the central refuge. The player investigates a strange radio signal through the forest station, abandoned airport, remote hamlet, hidden cave, waterfall and flooded valley. The last recording at the refuge creates a cliffhanger for the next chapter.

Clue discoveries are saved locally. The field journal can be opened at any time and pauses gameplay. The current objective updates as evidence is found.

## Roleplay characters

Remote hamlet residents now have witness dialogue with different accounts of the night the settlement was abandoned. The remote ranger has a radio-operator background and points the player toward the unknown 17.04 frequency. Existing merchants, guards and residents keep their established dialogue and delivery roles.

## Character RPG progression

- XP and levels are saved locally.
- Each level grants one talent point.
- Story clues award 65 XP each.
- Mystery artifacts award their configured XP.
- Successful supply deliveries award 50 XP.
- Four attributes can be increased up to rank 10:
  - Endurance: increases stamina capacity, reduces sprint drain and improves stamina recovery.
  - Combat: increases melee damage.
  - Survival: reduces incoming damage.
  - Exploration: increases story clue detection radius.

## Thriller presentation

Discoveries show a field-report panel and a short, restrained tension overlay. The tone is suspense and psychological thriller: strange recordings, abandoned evidence, contradictory witness accounts and a cliffhanger. There are no graphic scenes or forced jump scares.

## Current limits

This is the first narrative/RPG implementation, not a complete branching RPG. Dialogue choices, reputation/faction consequences, cinematic cutscenes, voice acting, enemy horror behaviors, and the next story chapter are not implemented yet. The UI and balancing still require Unity editor and low-end Android runtime validation.

## Chapter I branching decision

At the final refuge recording, the player must choose one of two permanent outcomes:

- Keep the recording secret: +15 Refuge reputation and -5 Survivor reputation.
- Reveal the recording: +15 Survivor reputation, -5 Refuge reputation and +5 Explorer reputation.

The choice is saved locally and cannot be repeated. The field journal records the decision and faction standings. The remote ranger and village witnesses change their dialogue based on the player's decision. This is the first persistent narrative branch; later chapters can use the saved decision as a story condition.

The talent panel now shows each attribute's current rank (0–10), disables unavailable upgrades and displays the available point count.
