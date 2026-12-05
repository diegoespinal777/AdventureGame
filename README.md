# Adventure Game (COMP2400)

A text-based C# console adventure game built incrementally across Lessons 01–10.
The player explores a small dungeon, survives the Grue, opens the Iron Door, pulls
a Lever, deals with a Goblin, and wins by recovering the Treasure from a locked Chest.

## Requirements

- .NET SDK 10 (the solution uses the `.slnx` format)

## Build, test, and run

From the repository root:

```cmd
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

## Project layout

```text
AdventureGame/
├── src/AdventureGame/            Game source (domain classes, commands, Program)
├── tests/AdventureGame.Tests/    xUnit tests
└── AdventureGame.slnx
```

## Commands

`GO <direction>`, `LOOK`, `TAKE <item>`, `DROP <item>`, `USE <item> [ON <target>]`,
`OPEN <object>`, `INTERACT <object>`, `INVENTORY`, `QUIT`

## Winning path (fresh game)

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
TAKE TREASURE
```

## Git history

Each lesson has its own branch (`lesson-01` … `lesson-10`) and a checkpoint commit
named `Lesson NN: Implemented and Verified`. `main` contains the final game.
