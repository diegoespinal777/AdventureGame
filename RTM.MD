# Requirement Traceability Matrix (RTM)

Traceability of every GDD requirement and rule to its implementation and evidence.
All source paths are relative to `src/AdventureGame/`; test classes are in
`tests/AdventureGame.Tests/`. Manual evidence refers to the runs in `README.MD`
(*Baseline Demonstration Scenario*).

Status values: **VERIFIED** = implemented and covered by passing automated tests and the
manual demonstration runs.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | `Room.Connect`, `Room.GetNeighbor` (`Room.cs`); dungeon setup in `Program.Main` (`Program.cs`); `RoomTests`, `RoomConnectionTests` | Eight interconnected rooms with reciprocal exits. |
| AGB-FR-002 | VERIFIED | `Program.ShowRoom(Player)`, `LookCommand`, `GoCommand`; `LampTests`, `DoorTests`, `LeverTests`, Run 1 | Shows description, exits, items, doors, mechanisms, creatures, and the chest of visible rooms. |
| AGB-FR-003 | VERIFIED | `Player.TryMove` (`Player.cs`), `GoCommand`, `Door.IsOpen`; `PlayerTests`, `DoorTests.TryMove_RejectsClosedDoorWithoutChangingReturnDirection` | Closed doors block movement until opened. |
| AGB-FR-004 | VERIFIED | `Player.TryMove` validation before mutation; `PlayerTests`, `DarknessStateTests`, `GoblinTests`, Run 1 (`GO NORTH`, `GO UP`) | Location and return direction preserved on every failure. |
| AGB-FR-005 | VERIFIED | `Room.IsLit`, `Program.HasLight`, `Program.ShowRoom(Player)`; `LampTests`, `DoorTests.RoomDisplay_ShowsDoorButConcealsUnlitArchive`, Run 2 | Archive is normally dark; a switched-on carried or dropped Lamp lights only its own room. |
| AGB-FR-006 | VERIFIED | Grue check in `Program.Main` (syntax → hazard → `Execute`), `Player.ReturnDirection`, safe Lamp reactivation; `GrueCommandTests` | Well-formed attempts are interrupted; malformed input, actual retreat, Lamp reactivation, and QUIT are safe. |
| AGB-FR-007 | VERIFIED | `Lamp : Item`, `Lamp.Toggle`, `Lamp.TryUse` (`Lamp.cs`); `LampTests`, `ItemUseTests`, Run 2 | USE toggles; TAKE/DROP preserve `IsOn`; activation does not redisplay the room. |
| AGB-FR-008 | VERIFIED | `Room.Items`, `Room.PlaceItem` (`Room.cs`); `ItemTests` | Rooms hold zero or more items through a read-only view. |
| AGB-FR-009 | VERIFIED | `Player.TryTake`, `TakeCommand`; `TakeTests` | Moves the original Item reference into inventory. |
| AGB-FR-010 | VERIFIED | `Player.Inventory`, `Program.ShowInventory`, `InventoryCommand`; `TakeTests`, Run 1 | Multiple carried items listed. |
| AGB-FR-011 | VERIFIED | `Player.TryDrop`, `DropCommand`; `TakeTests.TryDrop_PersistsThroughTravelAndCanBeRetaken` | Item returns to the current room. |
| AGB-FR-012 | VERIFIED | `UseCommand`, virtual `Item.TryUse` (`Item.cs`); `ItemUseTests` | Only carried items can be used. |
| AGB-FR-013 | VERIFIED | Overrides in `Lamp.cs`, `Potion.cs`, `Weapon.cs`; `Player.TryRecoverWithPotion`; `ItemUseTests`, Run 1 | Lamp toggles, Potion heals only when Wounded, Weapon removes the named Goblin; invalid targets rejected. |
| AGB-FR-014 | VERIFIED | `Door` (locked Iron Door, unlocked closed Wooden Door), `TreasureChest` (`Door.cs`, `TreasureChest.cs`); `DoorTests`, `GrueCommandTests.WoodenDoor_UnlockedClosedDoorOpensWithoutKey` | Chest starts locked; one locked and one unlocked closed door. |
| AGB-FR-015 | VERIFIED | `Door.TryOpen`, `TreasureChest.TryOpen`, `Player.Carries` (reference identity); `DoorTests`, `TreasureChestTests` | Lookalike keys rejected; keys are never consumed. |
| AGB-FR-016 | VERIFIED | `IOpenable`, `OpenCommand`, `Room.FindOpenable`; `DoorTests`, `TreasureChestTests` | Already-open objects report feedback without state change. |
| AGB-FR-017 | VERIFIED | `IInteractable`, `Lever.TryInteract`, `InteractCommand`; `LeverTests`, `InteractableTests` | Lever connects Storage NORTH ↔ Workshop SOUTH once. |
| AGB-FR-018 | VERIFIED | `Room.Goblins`, `Room.PlaceGoblin` (`Room.cs`); `GoblinTests` | Zero or more creatures per room. |
| AGB-FR-019 | VERIFIED | `Goblin.TryBlockPassage` (`Goblin.cs`) vs. Grue hazard in `Program.Main`; `GoblinTests` | Goblin guards one exit; Grue acts at command start. |
| AGB-FR-020 | VERIFIED | `Player.ReceiveGoblinAttack`, `Player.TryMove`, `Weapon.TryUse`, `Room.RemoveGoblin`; `GoblinTests`, `ItemUseTests` | Healthy → Wounded, Wounded → Defeated; defeated Goblin removed. |
| AGB-FR-021 | VERIFIED | `TreasureChest`, `Room.PlaceChest`, Inner Hall setup; `TreasureChestTests` | Chest holds the Treasure reference. |
| AGB-FR-022 | VERIFIED | `TreasureChest.TryOpen` → `Room.PlaceItem`; `TreasureChestTests` | Treasure becomes a room item only after a successful OPEN. |
| AGB-FR-023 | VERIFIED | `player.Carries(treasure)` check in `Program.Main`; `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory` | Victory is derived from inventory, not a stored flag. |
| AGB-FR-024 | VERIFIED | `PlayerHealth`, `Player.IsDefeated`, `Player.Defeat`, game-over check in `Program.Main`; `GoblinTests`, `GrueCommandTests` | Grue and Goblin share one termination rule. |
| AGB-FR-025 | VERIFIED | `Program.QUIT` branch, `Program.NormalizeInput` (EOF → QUIT); `GrueCommandTests`, Run 3+ | Safe in light and darkness. |
| AGB-RULE-001 | VERIFIED | `Room.PlaceItem` duplicate check, transfer methods, `TreasureChest` release; `ItemTests`, `TreasureChestTests` | Unique initial placement maintained by the dungeon designer. |
| AGB-RULE-002 | VERIFIED | `Player.TryTake`, `Player.TryDrop`; `TakeTests` | Same reference moves between room and inventory. |
| AGB-RULE-003 | VERIFIED | Persistent object state (Door, Lever via room graph, Goblin removal, Item locations); `LeverTests`, `DoorTests`, `ItemUseTests`, Run 1 | Revisits show open doors, lever passage, and absent Goblin. |
| AGB-RULE-004 | VERIFIED | Base `Item.TryUse`, separate Item/Interactable/Openable lookups; `LeverTests.DisplayAndInventory_UseCorrectObjectCategories`, Run 1 (`TAKE LEVER`, `INTERACT IRON DOOR`) | Unsupported actions rejected with feedback. |
| AGB-RULE-005 | VERIFIED | Polymorphism: `ICommand`, `Item.TryUse` overrides, `IOpenable`, `IInteractable`; `ItemUseTests`, `CommandDispatchTests`, `TreasureChestTests` | Door and Chest respond differently to OPEN. |
| AGB-NFR-001 | VERIFIED | Console loop in `Program.Main`; Run 1 | Text-based interface. |
| AGB-NFR-002 | VERIFIED | Messages returned by every domain operation and command; `GrueCommandTests` | Clear success, failure, and defeat feedback. |
| AGB-NFR-003 | VERIFIED | `ICommand.HasValidArguments`, `UseCommand.TryParseArguments`, `FindCommand`; `InputTests`, `GrueCommandTests` | Unknown/malformed input never crashes. |
| AGB-NFR-004 | VERIFIED | Repeatable runs in `README.MD`; end-to-end `GrueCommandTests` | Deterministic, fixed dungeon. |
| AGB-NFR-005 | VERIFIED | `AdventureGame.slnx`, projects, `README.MD`, `.github/workflows/dotnet.yml` | Clone → restore → build → test → run. |
| AGB-NFR-006 | VERIFIED | `ICommand.DescribeInterruptedAttempt` in each command; `GrueCommandTests.InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects` | Command-specific Grue narration with generic defeat line. |
| BONUS: MAP | VERIFIED | `MapCommand.cs`, `Player.HasVisited`; `MapCommandTests`, `GrueCommandTests.Map_ShowsExploredDungeonAndFollowsGrueRules` | Draws visited rooms, unexplored neighbors as `[?]`, closed doors as `#`; follows Grue rules. |
