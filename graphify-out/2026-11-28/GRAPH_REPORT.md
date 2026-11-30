# Graph Report - After LIfe  (2026-11-28)

## Corpus Check
- 56 files · ~19,918 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 716 file(s) not represented in the graph (top: .meta 559, .asset 92, .prefab 23)

## Summary
- 563 nodes · 934 edges · 62 communities (16 shown, 46 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 30 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `30607946`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- unityengine
- PressurePlate
- DimensionAnimation
- Enemy
- CollectibleType
- PushableBlock
- SaveData
- After Life (Unity project folder "After LIfe")
- MonoBehaviour
- GameManager
- PlayerRespawn
- ChaserEnemy
- PlayerController
- AudioManager
- Dimension
- IntroCutscene
- DimensionSprite
- Checkpoint
- DimensionOverlapCheck

## God Nodes (most connected - your core abstractions)
1. `SaveData` - 25 edges
2. `LevelSaver` - 23 edges
3. `PlayerController` - 20 edges
4. `PlayerRespawn` - 19 edges
5. `GameManager` - 18 edges
6. `ChaserEnemy` - 18 edges
7. `PressurePlate` - 18 edges
8. `PauseMenu` - 17 edges
9. `OrbCounter` - 16 edges
10. `AudioManager` - 16 edges

## Surprising Connections (you probably didn't know these)
- `Game design (agreed)` --references--> `CheckpointHint`  [INFERRED]
  CLAUDE.md → Assets/Scripts/UI/CheckpointHint.cs
- `OrbCounter` --references--> `GameSettings`  [EXTRACTED]
  Assets/Scripts/Systems/OrbCounter.cs → Assets/Scripts/Data/GameSettings.cs
- `LevelSaver` --references--> `LevelData`  [EXTRACTED]
  Assets/Scripts/Systems/LevelSaver.cs → Assets/Scripts/Data/LevelData.cs
- `PauseMenu` --references--> `GameManager`  [EXTRACTED]
  Assets/Scripts/UI/PauseMenu.cs → Assets/Scripts/Systems/GameManager.cs
- `CollectibleDisplay` --references--> `KeyInventory`  [EXTRACTED]
  Assets/Scripts/UI/CollectibleDisplay.cs → Assets/Scripts/Systems/KeyInventory.cs

## Import Cycles
- None detected.

## Communities (62 total, 46 thin omitted)

### Community 1 - "unityengine"
Cohesion: 0.07
Nodes (7): AfterLife.UI, AfterLife.Dimensions, AfterLife.Enemies, AfterLife.Player, AfterLife.Data, AfterLife.Interactables, AfterLife.Systems

### Community 2 - "PressurePlate"
Cohesion: 0.15
Nodes (3): PressurePlate, IsPressed, UniqueId

### Community 3 - "DimensionAnimation"
Cohesion: 0.06
Nodes (14): DimensionAnimation, Door, IsOpen, UniqueId, DoorHandle, KeyLock, IsUnlocked, UniqueId (+6 more)

### Community 4 - "Enemy"
Cohesion: 0.12
Nodes (4): Enemy, Body, Data, PatrolEnemy

### Community 5 - "CollectibleType"
Cohesion: 0.40
Nodes (4): CollectibleType, Heart, Key, Orb

### Community 7 - "SaveData"
Cohesion: 0.07
Nodes (15): SaveData, ActivatedIds, Blocks, CarriedOrbs, CheckpointId, CollectedIds, Dimension, HeldKeyIds (+7 more)

### Community 8 - "After Life (Unity project folder "After LIfe")"
Cohesion: 0.29
Nodes (6): After Life (Unity project folder "After LIfe"), Code style (AAA, not junior), Game design (agreed), graphify, How we work (rules), Stages

### Community 9 - "MonoBehaviour"
Cohesion: 0.05
Nodes (11): DimensionBackground, Interactable, PlayerInteractor, Health, Current, IsDead, IsFull, ParallaxLayer (+3 more)

### Community 10 - "GameManager"
Cohesion: 0.07
Nodes (18): EnemyData, ContactDamage, DetectionRange, JumpVelocity, MoveSpeed, PatrolDistance, GameEventChannel, GameSettings (+10 more)

### Community 11 - "PlayerRespawn"
Cohesion: 0.06
Nodes (9): BlockState, Id, Position, DimensionManager, Current, DimensionWorld, IsVisible, PlayerRespawn (+1 more)

### Community 17 - "ChaserEnemy"
Cohesion: 0.11
Nodes (6): ChaserEnemy, Collectible, Clue, Type, UniqueId, LevelExit

### Community 18 - "PlayerController"
Cohesion: 0.12
Nodes (3): PlayerController, IsGrounded, UIDrift

### Community 22 - "AudioManager"
Cohesion: 0.11
Nodes (5): AudioManager, OrbCounter, Carried, Count, Total

### Community 24 - "Dimension"
Cohesion: 0.50
Nodes (3): Dimension, Light, Shadow

### Community 25 - "IntroCutscene"
Cohesion: 0.08
Nodes (4): ClueDisplay, CollectibleDisplay, IntroCutscene, MainMenu

### Community 27 - "Checkpoint"
Cohesion: 0.18
Nodes (4): Checkpoint, IsReached, RespawnPosition, UniqueId

## Knowledge Gaps
- **62 isolated node(s):** `MenuSceneName`, `FirstLevel`, `TotalOrbs`, `LevelId`, `DisplayName` (+57 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 229 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **46 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `LevelSaver` connect `SaveData` to `unityengine`, `DimensionAnimation`, `MonoBehaviour`, `GameManager`, `PlayerRespawn`, `AudioManager`?**
  _High betweenness centrality (0.087) - this node is a cross-community bridge._
- **What connects `MenuSceneName`, `FirstLevel`, `TotalOrbs` to the rest of the system?**
  _62 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.07287784679089027 - nodes in this community are weakly interconnected._
- **Why does `Enemy` connect `Enemy` to `unityengine`, `MonoBehaviour`?**
  _High betweenness centrality (0.065) - this node is a cross-community bridge._
- **Should `DimensionAnimation` be split into smaller, more focused modules?**
  _Cohesion score 0.05612244897959184 - nodes in this community are weakly interconnected._
- **Why does `GameManager` connect `GameManager` to `DimensionOverlapCheck`, `unityengine`, `PlayerRespawn`, `MonoBehaviour`?**
  _High betweenness centrality (0.061) - this node is a cross-community bridge._
- **Should `Enemy` be split into smaller, more focused modules?**
  _Cohesion score 0.11857707509881422 - nodes in this community are weakly interconnected._