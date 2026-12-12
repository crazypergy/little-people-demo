# Scope Statement: Farming State Machine Demo

## Objective

Demonstrate how state machines can control game behavior in a variety of situations while keeping the code clean and easy to understand.

## Deliverables

- Unity project (C#) in a GitHub repository
- Scope statement and work breakdown structure (WBS) in `docs/`
- Playable web build hosted on itch.io

## In Scope

- A small grid of farm tiles
- Tilling, planting, watering and harvesting
- A “sleep” action that advances the day
- Free third-party art and sound effects
- An on-screen view of each tile’s current state
- Four state machines:

| State machine | States |
|---|---|
| Soil | Untilled, Tilled, Planted |
| Crop | Seed, Sprout, Growing, Ripe, Harvested |
| Player | Idle, Walking, Using Tool |
| Game | Title, Playing, Paused |

## Out of Scope

- Inventory, money and shops
- Non-player characters (NPCs)
- Saving and loading
- Seasons and weather
- Creating original art or audio

## Constraints

- Target completion: December 31, 2026
- Development time: at most one hour a day, a few days a week
- Tools: Unity, C# and GitHub
- Asset licenses must allow use in the web build, and any files committed to the public repository must allow redistribution

## Assumptions

- Reviewers play in a desktop browser with a keyboard and mouse.
- Watering lasts one day. An unwatered crop does not grow, but it does not wither.

## Priorities

Soil, crops and the web build come first, and art and sound are added once that core loop works. If time runs short, the game state machine is dropped first, and then the player state machine is simplified.

## Acceptance Criteria

- A player can till, plant, water, sleep and harvest a crop from start to finish.
- A crop advances one stage only if it was watered before the player sleeps.
- The web build on itch.io completes this loop with no crashes, errors or blocking bugs.
- Each tile’s current state is visible on screen.
- Tilling, planting, watering and harvesting each play a sound effect.
- The README credits all art and sound sources.
