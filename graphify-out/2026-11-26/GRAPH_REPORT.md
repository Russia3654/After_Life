# Graph Report - After LIfe  (2026-11-26)

## Corpus Check
- 35 files · ~37,931 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 123 file(s) not represented in the graph (top: .meta 71, .asset 41, .unity 3)

## Summary
- 273 nodes · 446 edges · 19 communities (13 shown, 6 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 11 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `cd38c28f`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- The Other Side (Unity project "After LIfe")
- unityengine
- PlayerController
- KeyLock
- Door
- Checkpoint
- Dimension
- MonoBehaviour
- DimensionOverlapCheck
- PressurePlate
- Health
- DimensionManager
- Enemy
- LevelData
- ChaserEnemy
- DimensionBackground

## God Nodes (most connected - your core abstractions)
1. `PlayerController` - 20 edges
2. `PressurePlate` - 18 edges
3. `ChaserEnemy` - 16 edges
4. `PlayerRespawn` - 16 edges
5. `DimensionManager` - 13 edges
6. `Checkpoint` - 13 edges
7. `PlayerInteractor` - 12 edges
8. `Door` - 12 edges
9. `DimensionOverlapCheck` - 12 edges
10. `AfterLife.Interactables` - 12 edges

## Surprising Connections (you probably didn't know these)
- `LevelData` --references--> `OrbClue`  [EXTRACTED]
  Assets/Scripts/Data/LevelData.cs → Assets/Scripts/Data/OrbClue.cs
- `Enemy` --references--> `EnemyData`  [EXTRACTED]
  Assets/Scripts/Enemies/Enemy.cs → Assets/Scripts/Data/EnemyData.cs
- `KeyLock` --references--> `KeyInventory`  [EXTRACTED]
  Assets/Scripts/Interactables/KeyLock.cs → Assets/Scripts/Systems/KeyInventory.cs
- `Collectible` --references--> `CollectibleType`  [EXTRACTED]
  Assets/Scripts/Interactables/Collectible.cs → Assets/Scripts/Interactables/CollectibleType.cs

## Import Cycles
- None detected.

## Communities (19 total, 6 thin omitted)

### Community 0 - "The Other Side (Unity project "After LIfe")"
Cohesion: 0.29
Nodes (6): Code style (AAA, not junior), Game design (agreed), graphify, How we work (rules), Stages, The Other Side (Unity project "After LIfe")

### Community 1 - "unityengine"
Cohesion: 0.10
Nodes (6): AfterLife.Dimensions, AfterLife.Enemies, AfterLife.Player, AfterLife.Data, AfterLife.Interactables, AfterLife.Systems

### Community 3 - "KeyLock"
Cohesion: 0.12
Nodes (7): KeyLock, IsUnlocked, UniqueId, Switch, IsOn, UniqueId, KeyInventory

### Community 4 - "Door"
Cohesion: 0.22
Nodes (3): Door, IsOpen, UniqueId

### Community 5 - "Checkpoint"
Cohesion: 0.24
Nodes (4): Checkpoint, IsReached, RespawnPosition, UniqueId

### Community 6 - "Dimension"
Cohesion: 0.50
Nodes (3): Dimension, Light, Shadow

### Community 7 - "MonoBehaviour"
Cohesion: 0.08
Nodes (5): DimensionWorld, LevelExit, PushableBlock, UniqueId, PlayerRespawn

### Community 8 - "DimensionOverlapCheck"
Cohesion: 0.10
Nodes (8): DimensionOverlapCheck, PatrolEnemy, Collectible, Type, UniqueId, CollectibleType, Key, Orb

### Community 9 - "PressurePlate"
Cohesion: 0.18
Nodes (3): PressurePlate, IsPressed, UniqueId

### Community 10 - "Health"
Cohesion: 0.20
Nodes (4): Hazard, Health, Current, IsDead

### Community 11 - "DimensionManager"
Cohesion: 0.10
Nodes (4): DimensionManager, Current, Interactable, PlayerInteractor

### Community 15 - "Enemy"
Cohesion: 0.15
Nodes (10): EnemyData, ContactDamage, DetectionRange, JumpVelocity, MoveSpeed, PatrolDistance, GameEventChannel, Enemy (+2 more)

### Community 16 - "LevelData"
Cohesion: 0.22
Nodes (7): LevelData, DisplayName, LevelId, SceneName, OrbClue, RequiredOrbs, Text

## Knowledge Gaps
- **39 isolated node(s):** `LevelId`, `DisplayName`, `SceneName`, `RequiredOrbs`, `Text` (+34 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 97 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **6 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PressurePlate` connect `PressurePlate` to `DimensionOverlapCheck`, `unityengine`, `KeyLock`, `MonoBehaviour`?**
  _High betweenness centrality (0.124) - this node is a cross-community bridge._
- **What connects `LevelId`, `DisplayName`, `SceneName` to the rest of the system?**
  _39 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.09634146341463415 - nodes in this community are weakly interconnected._
- **Why does `PlayerController` connect `PlayerController` to `unityengine`, `Checkpoint`, `MonoBehaviour`, `DimensionOverlapCheck`, `DimensionManager`?**
  _High betweenness centrality (0.117) - this node is a cross-community bridge._
- **Should `KeyLock` be split into smaller, more focused modules?**
  _Cohesion score 0.12380952380952381 - nodes in this community are weakly interconnected._
- **Why does `PlayerRespawn` connect `MonoBehaviour` to `DimensionOverlapCheck`, `unityengine`?**
  _High betweenness centrality (0.092) - this node is a cross-community bridge._
- **Should `MonoBehaviour` be split into smaller, more focused modules?**
  _Cohesion score 0.0784313725490196 - nodes in this community are weakly interconnected._