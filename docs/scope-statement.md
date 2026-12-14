# Scope Statement: Little People State Machine Demo

## Objective

Demonstrate how finite state machines can drive character AI in a variety of situations, such as movement, needs, mood and interaction, while keeping the code clean and easy to understand.

## Deliverables

- Unity project (C#) in a GitHub repository
- Scope statement, work breakdown structure (WBS) and state machine diagrams in `docs/`
- README with state diagrams and a link to the web build
- Playable web build hosted on itch.io

## Development Approach

Work is done in short Scrum-style sprints, easiest features first. Each sprint ends with a working build, so there is always something to show.

## In Scope

- A 2D scene with several small characters shown as placeholder shapes
- Characters wander the screen and pause to idle
- Characters greet each other on contact, with a short cooldown
- The environment spawns random food and toys
- Eating: touching food makes a character pick it up and eat it, raising its fullness. It will not eat again until it is hungry.
- Playing: touching a toy makes a character stay still and play for a while
- Mood: characters are Calm or Angry
- Hunger: fullness drains over time and is tracked as a number, not a state. Hungry characters seek out food, and a timer delays the change from hungry to angry.
- Anger spreads through angry greetings. A full character resists it better and may calm an angry character.
- Angry characters seek out playing characters. Playing calms them, and a character with a toy cannot be angry.
- Behavior values (timers, chances, speeds) exposed in the Unity Inspector
- An on-screen view of each character's current state

### State machines

| State machine | States |
|---|---|
| Action | Wander, Idle, Greet, Seek Food, Eat, Play, Seek Player |
| Mood | Calm, Angry |

Priority when choosing an action: seek food if hungry and food is available, then seek a playing character if angry, otherwise wander.

## Out of Scope

- Player interaction with the characters (backlog)
- Art and sound effects (backlog); placeholder shapes are used for now
- Inventory, money and shops
- Saving and loading
- Seasons and weather

## Backlog

Planned for a later update, after the core state machines work:

- Player interaction with the characters
- Free third-party art and sound effects replacing the placeholder shapes. Licenses must allow use in the web build, and any files committed to the public repository must allow redistribution. Sources are credited in the README.

## Constraints

- Target completion: December 31, 2026, for the first two sprints (a character that wanders and idles, and characters that greet each other). The remaining sprints follow as time allows.
- Development time: at most one hour a day, a few days a week
- Tools: Unity, C# and GitHub

## Assumptions

- Reviewers play in a desktop browser.
- Characters need no art or sound to show the state machine behavior, so both are deferred to the backlog.

## Priorities

A working, easy-to-read state machine comes first. If time runs short, later sprints are dropped rather than rushed, starting with spreading moods.

## Acceptance Criteria

- A character switches between Wander and Idle through a state machine.
- Characters greet each other on contact, and the greeting cooldown prevents endless repeats.
- A hungry character seeks food, eats it and does not eat again until hungry.
- A character that touches a toy stays still, plays and cannot be angry while playing.
- A hungry character turns angry only after the timer runs out.
- Anger spreads through greetings, and full characters resist it better.
- Angry characters seek out playing characters and calm down.
- The itch.io web build runs these behaviors with no crashes, errors or blocking bugs.
- Each character's current state is visible on screen.
