# Stealth Thief

A third-person stealth game made with Unity 6 (URP). Sneak into an office, take guards down silently, remove the bodies and escape by car with as much money as you can carry.

**Play it on itch.io:** https://selimbey13.itch.io/stealththief

![Sneaking behind a guard](Media/corridor.png)

This repository contains only the gameplay scripts. Art, audio and scene assets are not included.

## Highlights

### Enemy perception: vision + hearing
`Enemy/EnemyVision.cs`, `Enemy/EnemyVoice.cs`, `States/SourceSoundManager.cs`

- **Vision is partial, not binary.** The guard raycasts from its eyes to several points on the player's body. Seeing only a shoulder around a corner is not the same as seeing the whole body.
- **The guard does not react instantly.** Once enough body parts are visible, a short timer starts. The fewer parts are visible, the longer the timer. If the player breaks line of sight before the timer ends, the guard does not raise the alarm.
- **Noise lowers the detection threshold.** `SourceSoundManager` turns the player's state (idle, crouch, walk, sprint, firing) into a noise value. Each guard scales that value by distance. A loud player is spotted with fewer visible body parts.
- **Hearing from behind.** A very loud noise behind the guard triggers an alert. A medium noise behind a wall sends the guard to search the last heard position.
- **Losing the player.** After an alert the guard keeps tracking the last seen position. If the player stays visible long enough the guard opens fire. If the player escapes, the guard switches to searching that position.
- **Performance.** Distance checks run in a 0.1 s coroutine instead of every frame.

### Dead bodies
`Enemy/DeadBodyChance.cs`, `Enemy/Enemy.cs`

A patrolling guard that sees a body starts a countdown. If every guard who saw a body is killed before the countdown ends, the run continues. Otherwise the mission fails. Bodies can be removed a few seconds after death.

### Knife takedown
`Combat/KnifeExecute.cs`, `InteractableScripts/Interactable/EnemyInteractable.cs`

A fixed sequence: player input is disabled, the player is moved into position behind the guard, the animation plays, the kill happens at the impact frame, and control returns when the clip ends. The kill timing comes from game logic, not from the animation.

### Shooting, IK and camera
`Combat/PlayerShooting.cs`, `Animation/IKController.cs`, `Camera/CameraController.cs`, `Weapon/ReloadManager.cs`

- Hands are placed on the weapon with Animator IK, aimed at the crosshair, with a recoil kick on each shot. During reload the IK weight blends out so the reload animation can play.
- The third-person camera runs in `LateUpdate` and uses a sphere cast to avoid clipping through walls.
- Camera shake is applied on top of the final rotation, not added to the stored yaw/pitch, so shake does not drift the aim.

### Input
`Input/InputManager.cs`

A persistent `InputManager` wraps the Input System and exposes plain C# events. Keyboard/mouse and gamepad are both supported, and UI prompts switch icons when the active device changes.

![Aiming with the suppressed pistol](Media/aim.png)

## Architecture notes

- **Events between independent systems, direct references inside one entity.** A guard's components hold direct references to each other: `Enemy` calls `EnemyVision` and `EnemyMovement` directly when it knows the target, and listens to their events for results. UI, audio and `GameManager` only communicate through events.
- **Game logic decides, visuals react.** Kill timing and other gameplay decisions do not wait on recoil, IK or animation.
- **Event subscriptions are cleaned up.** Static events are unsubscribed so scene changes do not leave dangling subscribers.
- **Enemy perception runs periodically.** Guard perception checks run in coroutines instead of every frame.

## What I'd do differently

- **Player detection uses an unnecessary physics query.** `EnemyVision` runs `OverlapSphereNonAlloc` to check if the player is inside the vision radius, but the distance to the player is already computed every 0.1 s. With a single player, `distance < sphereRadius` gives the same answer for free. The overlap query is still the right tool for dead bodies, where there are many targets with unknown positions.
- **Longer search after losing the player.** A guard walks to the player's last known position and returns to patrol as soon as it arrives. A longer search (waiting, looking around, checking nearby points) would make guards feel smarter, but in a short level it would mostly slow the pace down, so I kept it simple. In a larger level I would extend it.

## Folder structure

| Folder | Contents |
|---|---|
| `Enemy` | Guard state, vision, hearing, movement, ragdoll |
| `Combat` | Shooting, knife takedown |
| `Animation` | Player/enemy animation and IK |
| `Camera` | Third-person camera |
| `States` | Player state machine, noise level |
| `Weapon` | Weapon switching, reload, slide recoil |
| `InteractableScripts`, `Interact` | Interaction system (valuables, doors, bodies, car) |
| `Game-Scor` | Game flow, score, results |
| `UI`, `Audio`, `Scene`, `Envanter`, `Input` | Menus, HUD, sound, scene data, loadout, input |

`Input/InputActions.cs` is generated by Unity from `InputActions.inputactions`.

## Tech

Unity 6 (6000.4) · URP · C# · Input System
