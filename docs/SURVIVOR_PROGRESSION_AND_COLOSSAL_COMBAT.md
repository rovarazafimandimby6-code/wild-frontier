# Survivor progression and colossal-creature combat

## Survivor progression (offline-first)
- New component: `SurvivorProgression`.
- 50-level progression with increasing XP thresholds and two skill points per level.
- Skill branches: Strength (damage), Endurance (health/stamina efficiency), Survival (reduced needs drain), Combat (damage).
- Progress is persisted locally through PlayerPrefs. The component exposes events and modifiers for existing HUD, health, needs and combat systems to consume.
- XP is awarded explicitly through `AddExperience(amount, reason)`; connect verified gameplay events (discoveries, crafting milestones, rescues, exploration, creature defeat) rather than granting XP for repetitive idle actions.

## Colossal creature combat
- New component: `ColossalCreatureCombat`.
- Damage zones: head, eyes, joints, limbs and exposed core.
- Ordinary body hits are deliberately inefficient. Precision weak-point hits, heavy attacks, stagger windows and exposed-core windows reward tactical play.
- Three health phases at 60% and 25% remaining health allow creature behaviour/animation systems to change attack patterns.
- Events expose health, weak-point hits, stagger, phase changes and defeat for HUD, VFX, audio, loot and progression integration.

## Intended encounter loop
1. Scout the creature and identify its attack tells and weak points.
2. Prepare supplies, ammunition/tools, medical items and an escape route.
3. Evade a telegraphed attack; exploit its recovery window to hit a joint, eye or exposed core.
4. Build stagger with coordinated attacks, then focus the exposed core.
5. Retreat, heal, reposition and repeat as the creature changes phase.
6. On confirmed defeat, award XP and rare salvage through the existing loot/economy systems.

## Integration status and limitations
These are reusable gameplay components, not a finished encounter. Existing weapon hit detection, creature AI/animation, attack telegraphs, weak-point colliders, HUD, loot rewards and multiplayer replication still need wiring. Do not place client-side damage calls directly into a networked encounter: route hit requests through the host and validate weapon, range, line of sight and cooldown on the server. Local progression is currently PlayerPrefs-based and must be moved to a server/profile save before competitive multiplayer.

# Colossal encounter wiring — follow-up

- `ColossalWeakPointHitbox` maps a collider on the creature rig to a weak-point category and forwards weapon damage to the creature combat component. Attach separate colliders to eyes, head, joints, limbs and core.
- `ColossalCreatureProgressionReward` listens for the defeat event and awards a configurable XP reward once to nearby survivors (or only the nearest survivor). The default participation radius is 120 world units; tune it to the scene scale.
- XP reward currently uses local `SurvivorProgression` components and local scene discovery. In online play, payout must be moved to the server and deduplicated by creature network ID before enabling rewards.
- The existing weapon hit-detection system must explicitly call `ApplyHit` on the hitbox. This patch does not invent weapon input, animation, creature AI or hit validation.

# Colossal attack patterns

`ColossalAttackPatternController` adds three telegraphed attacks:
- Ground slam: broad radial danger zone, longer warning and recovery.
- Sweeping strike: forward arc with a shorter warning.
- Charge impact: narrow forward danger zone with high damage and long recovery.

The controller emits `AttackTelegraphed`, `AttackImpact` and `AttackRecovered` events. A scene combat adapter must subscribe to impact and apply damage through the existing health system. For online play, only the host should execute and validate attacks; do not apply damage directly from a remote client. Configure `targetLayers` to include player hitboxes only, excluding creature, scenery and trigger layers. The attack controller does not move the creature or author animations; AI and animation state machines must call `TryBeginAttack` when their decision logic selects an attack.
