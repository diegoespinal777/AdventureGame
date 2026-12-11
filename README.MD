# Adventure Game (COMP2400 Capstone)

A text-based C# console adventure game built incrementally across Lessons 01–10.
The player explores a dungeon, survives the Grue, unlocks the Iron Door, pulls a
Lever, deals with a Goblin, and wins by recovering the Treasure from a locked Chest.

Bonus feature: a `MAP` command that draws the explored part of the dungeon.

## Requirements

- Git
- .NET SDK 10 (the solution uses the `.slnx` format) — check with `dotnet --version`

## Clone, restore, build, test, and run

```cmd
git clone https://github.com/diegoespinal777/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

The same build and test steps run automatically on every push through GitHub Actions
(`.github/workflows/dotnet.yml`).

## Project layout

```text
AdventureGame/
├── src/AdventureGame/            Game source (domain classes, commands, Program)
├── tests/AdventureGame.Tests/    xUnit tests
├── RTM.MD                        GDD requirement traceability matrix
├── README.MD
└── AdventureGame.slnx
```

## Commands

| Command                       | Description                                      |
| ----------------------------- | ------------------------------------------------ |
| `GO <direction>`              | Move NORTH, SOUTH, EAST, or WEST                 |
| `LOOK`                        | Describe the current room                        |
| `TAKE <item>` / `DROP <item>` | Move an item between the room and your inventory |
| `INVENTORY`                   | List carried items                               |
| `USE <item> [ON <target>]`    | Use a carried item (Lamp, Potion, Weapon)        |
| `OPEN <object>`               | Open a door or the treasure chest                |
| `INTERACT <object>`           | Interact with a mechanism (Lever)                |
| `MAP`                         | **Bonus:** draw the explored dungeon             |
| `QUIT`                        | End the game                                     |

Commands are case-insensitive and object names may have several words.

## Dungeon

```text
 [Reading Room]---[Archive*]                [Workshop: Potion, Goblin]---[Inner Hall: Chest Key, Treasure Chest]
                      |                              | (Lever passage)
 [Entrance]-------[Gallery]---Iron Door---[Storage: Weapon, Lever]---Wooden Door---[Armory: Rusty Shield]
                 Lamp, Old Coin,
                 Copper Ring

 * Archive is dark (Brass Token, Iron Key)
```

## Baseline Demonstration Scenario (GDD section 9)

Start a **fresh game** (`dotnet run --project src/AdventureGame`) for every run below.

### Run 1 — Successful adventure, command handling, and persistence (9.1, 9.4, 9.5)

```text
LOOK
GO NORTH
JUMP
GO
LOOK EXTRA
GO UP
go east
TAKE OLD COIN
TAKE LAMP
INVENTORY
DROP OLD COIN
LOOK
USE COPPER RING
GO EAST
OPEN IRON DOOR
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
TAKE OLD COIN
OPEN IRON DOOR
INVENTORY
OPEN IRON DOOR
GO EAST
TAKE LEVER
INTERACT IRON DOOR
GO NORTH
INTERACT LEVER
INTERACT LEVER
GO EAST
OPEN WOODEN DOOR
GO EAST
GO WEST
TAKE WEAPON
USE WEAPON
USE WEAPON ON DRAGON
USE WEAPON ON
USE WEAPON ON GOBLIN ON GOBLIN
GO NORTH
TAKE POTION
USE POTION
USE POTION ON GOBLIN
USE LAMP ON GOBLIN
GO EAST
USE POTION
INVENTORY
USE WEAPON ON GOBLIN
LOOK
GO SOUTH
GO WEST
GO EAST
GO NORTH
GO EAST
MAP
TAKE TREASURE
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
INVENTORY
TAKE TREASURE
```

### Run 2 — Darkness without a fatal outcome (9.2)

```text
GO EAST
GO NORTH
FLY NORTH
LOOK EXTRA
GO SOUTH
TAKE LAMP
GO NORTH
USE LAMP
LOOK
USE LAMP
USE LAMP
LOOK
DROP LAMP
LOOK
USE LAMP
TAKE LAMP
GO SOUTH
DROP LAMP
GO NORTH
GO SOUTH
QUIT
```

### Run 3+ — Fatal outcomes (separate runs)

| GDD                             | Commands                                                                                                                                                     | Expected                           |
| ------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ | ---------------------------------- |
| 9.2 unavailable action          | `GO EAST`, `GO NORTH`, `DROP MICROPHONE`                                                                                                                     | Grue defeat before normal feedback |
| 9.2 otherwise successful action | `GO EAST`, `GO NORTH`, `TAKE BRASS TOKEN`                                                                                                                    | Grue defeat; token is not taken    |
| 9.2 wrong exit                  | `GO EAST`, `GO NORTH`, `GO WEST`                                                                                                                             | Grue defeat before movement        |
| 9.3 Goblin defeat               | `GO EAST`, `TAKE LAMP`, `USE LAMP`, `GO NORTH`, `TAKE IRON KEY`, `GO SOUTH`, `OPEN IRON DOOR`, `GO EAST`, `INTERACT LEVER`, `GO NORTH`, `GO EAST`, `GO EAST` | Wounded, then Defeated; game ends  |
| 9.6 QUIT in light               | `QUIT`                                                                                                                                                       | Normal exit                        |
| 9.6 QUIT in darkness            | `GO EAST`, `GO NORTH`, `QUIT`                                                                                                                                | Normal exit, no Grue               |

## Git history

Each lesson has its own branch (`lesson-01` … `lesson-10`) and a checkpoint commit
named `Lesson NN: Implemented and Verified`. The `capstone` branch adds the unlocked
Wooden Door, the Reading Room, the `MAP` bonus, `RTM.MD`, and this README. `main`
contains the final game.
