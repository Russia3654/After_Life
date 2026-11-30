# Graph Report - After LIfe  (2026-11-27)

## Corpus Check
- 48 files · ~42,440 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 225 file(s) not represented in the graph (top: .meta 133, .asset 47, .shader 18)

## Summary
- 469 nodes · 793 edges · 42 communities (13 shown, 29 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 23 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `7cf7ffce`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- unityengine
- PlayerController
- Door
- Enemy
- PressurePlate
- PushableBlock
- SaveData
- LevelData
- HealthDisplay
- GameManager
- DimensionManager
- OrbCounter
- ChaserEnemy
- PlayerRespawn
- Dimension
- MonoBehaviour
- Checkpoint

## God Nodes (most connected - your core abstractions)
1. `SaveData` - 25 edges
2. `LevelSaver` - 23 edges
3. `PlayerController` - 20 edges
4. `GameManager` - 19 edges
5. `PlayerRespawn` - 19 edges
6. `PressurePlate` - 18 edges
7. `OrbCounter` - 17 edges
8. `ChaserEnemy` - 17 edges
9. `PauseMenu` - 17 edges
10. `Enemy` - 17 edges

## Surprising Connections (you probably didn't know these)
- `Game design (agreed)` --references--> `LevelData`  [INFERRED]
  CLAUDE.md → Assets/Scripts/Data/LevelData.cs
- `OrbCounter` --references--> `GameSettings`  [EXTRACTED]
  Assets/Scripts/Systems/OrbCounter.cs → Assets/Scripts/Data/GameSettings.cs
- `ClueDisplay` --references--> `GameSettings`  [EXTRACTED]
  Assets/Scripts/UI/ClueDisplay.cs → Assets/Scripts/Data/GameSettings.cs
- `MainMenu` --references--> `GameManager`  [EXTRACTED]
  Assets/Scripts/UI/MainMenu.cs → Assets/Scripts/Systems/GameManager.cs
- `PauseMenu` --references--> `GameManager`  [EXTRACTED]
  Assets/Scripts/UI/PauseMenu.cs → Assets/Scripts/Systems/GameManager.cs

## Import Cycles
- None detected.

## Communities (42 total, 29 thin omitted)

### Community 1 - "unityengine"
Cohesion: 0.08
Nodes (10): OrbClue, RequiredOrbs, Text, AfterLife.UI, AfterLife.Dimensions, AfterLife.Enemies, AfterLife.Player, AfterLife.Data (+2 more)

### Community 3 - "Door"
Cohesion: 0.07
Nodes (14): DimensionWorld, IsVisible, Door, IsOpen, UniqueId, KeyLock, IsUnlocked, UniqueId (+6 more)

### Community 4 - "Enemy"
Cohesion: 0.11
Nodes (4): Enemy, Body, Data, PatrolEnemy

### Community 5 - "PressurePlate"
Cohesion: 0.20
Nodes (3): PressurePlate, IsPressed, UniqueId

### Community 7 - "SaveData"
Cohesion: 0.10
Nodes (11): SaveData, ActivatedIds, Blocks, CarriedOrbs, CheckpointId, CollectedIds, Dimension, HeldKeyIds (+3 more)

### Community 8 - "LevelData"
Cohesion: 0.08
Nodes (18): EnemyData, ContactDamage, DetectionRange, JumpVelocity, MoveSpeed, PatrolDistance, GameEventChannel, LevelData (+10 more)

### Community 10 - "GameManager"
Cohesion: 0.09
Nodes (9): GameSettings, FirstLevel, MenuSceneName, TotalOrbs, GameManager, SaveSystem, FilePath, HasSave (+1 more)

### Community 11 - "DimensionManager"
Cohesion: 0.09
Nodes (4): DimensionManager, Current, Interactable, PlayerInteractor

### Community 16 - "OrbCounter"
Cohesion: 0.10
Nodes (6): OrbCounter, Carried, Count, Total, ClueDisplay, CollectibleDisplay

### Community 18 - "PlayerRespawn"
Cohesion: 0.07
Nodes (6): PlayerRespawn, Health, Current, IsDead, IsFull, PauseMenu

### Community 24 - "Dimension"
Cohesion: 0.50
Nodes (3): Dimension, Light, Shadow

### Community 32 - "MonoBehaviour"
Cohesion: 0.07
Nodes (11): DimensionOverlapCheck, Collectible, Type, UniqueId, CollectibleType, Heart, Key, Orb (+3 more)

### Community 38 - "Checkpoint"
Cohesion: 0.16
Nodes (7): BlockState, Id, Position, Checkpoint, IsReached, RespawnPosition, UniqueId

## Knowledge Gaps
- **63 isolated node(s):** `MenuSceneName`, `FirstLevel`, `TotalOrbs`, `How we work (rules)`, `Code style (AAA, not junior)` (+58 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 183 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **29 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `LevelSaver` connect `SaveData` to `MonoBehaviour`, `unityengine`, `LevelData`, `OrbCounter`, `PlayerRespawn`?**
  _High betweenness centrality (0.138) - this node is a cross-community bridge._
- **What connects `MenuSceneName`, `FirstLevel`, `TotalOrbs` to the rest of the system?**
  _63 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.07879428873611846 - nodes in this community are weakly interconnected._
- **Why does `Enemy` connect `Enemy` to `MonoBehaviour`, `ChaserEnemy`, `unityengine`?**
  _High betweenness centrality (0.117) - this node is a cross-community bridge._
- **Should `Door` be split into smaller, more focused modules?**
  _Cohesion score 0.06666666666666667 - nodes in this community are weakly interconnected._
- **Why does `GameManager` connect `GameManager` to `MonoBehaviour`, `unityengine`, `PlayerRespawn`?**
  _High betweenness centrality (0.078) - this node is a cross-community bridge._
- **Should `Enemy` be split into smaller, more focused modules?**
  _Cohesion score 0.10666666666666667 - nodes in this community are weakly interconnected._