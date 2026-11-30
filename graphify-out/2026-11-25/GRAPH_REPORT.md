# Graph Report - After LIfe  (2026-11-25)

## Corpus Check
- 26 files · ~35,892 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 108 file(s) not represented in the graph (top: .meta 59, .asset 38, .unity 3)

## Summary
- 191 nodes · 289 edges · 14 communities (9 shown, 5 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 6 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `dfb1fe33`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- The Other Side (Unity project "After LIfe")
- unityengine
- PlayerController
- KeyLock
- Door
- Checkpoint
- DimensionBackground
- DimensionOverlapCheck
- PressurePlate
- Dimension
- PlayerInteractor
- DimensionManager
- MonoBehaviour

## God Nodes (most connected - your core abstractions)
1. `PlayerController` - 20 edges
2. `PressurePlate` - 18 edges
3. `DimensionManager` - 13 edges
4. `Checkpoint` - 13 edges
5. `AfterLife.Interactables` - 12 edges
6. `PlayerInteractor` - 12 edges
7. `Door` - 12 edges
8. `DimensionOverlapCheck` - 11 edges
9. `KeyLock` - 10 edges
10. `Switch` - 9 edges

## Surprising Connections (you probably didn't know these)
- `KeyLock` --references--> `KeyInventory`  [EXTRACTED]
  Assets/Scripts/Interactables/KeyLock.cs → Assets/Scripts/Systems/KeyInventory.cs
- `Collectible` --references--> `CollectibleType`  [EXTRACTED]
  Assets/Scripts/Interactables/Collectible.cs → Assets/Scripts/Interactables/CollectibleType.cs

## Import Cycles
- None detected.

## Communities (14 total, 5 thin omitted)

### Community 0 - "The Other Side (Unity project "After LIfe")"
Cohesion: 0.29
Nodes (6): Code style (AAA, not junior), Game design (agreed), graphify, How we work (rules), Stages, The Other Side (Unity project "After LIfe")

### Community 1 - "unityengine"
Cohesion: 0.13
Nodes (5): AfterLife.Dimensions, AfterLife.Player, AfterLife.Data, AfterLife.Interactables, AfterLife.Systems

### Community 2 - "PlayerController"
Cohesion: 0.13
Nodes (4): PushableBlock, UniqueId, PlayerController, IsGrounded

### Community 3 - "KeyLock"
Cohesion: 0.14
Nodes (7): GameEventChannel, KeyLock, IsUnlocked, UniqueId, Switch, IsOn, UniqueId

### Community 4 - "Door"
Cohesion: 0.22
Nodes (3): Door, IsOpen, UniqueId

### Community 5 - "Checkpoint"
Cohesion: 0.22
Nodes (4): Checkpoint, IsReached, RespawnPosition, UniqueId

### Community 7 - "DimensionOverlapCheck"
Cohesion: 0.09
Nodes (8): DimensionOverlapCheck, DimensionWorld, Collectible, Type, UniqueId, CollectibleType, Key, Orb

### Community 9 - "PressurePlate"
Cohesion: 0.18
Nodes (3): PressurePlate, IsPressed, UniqueId

### Community 10 - "Dimension"
Cohesion: 0.50
Nodes (3): Dimension, Light, Shadow

## Knowledge Gaps
- **26 isolated node(s):** `UniqueId`, `Code style (AAA, not junior)`, `Game design (agreed)`, `graphify`, `How we work (rules)` (+21 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 76 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **5 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PressurePlate` connect `PressurePlate` to `unityengine`, `MonoBehaviour`, `DimensionBackground`, `DimensionOverlapCheck`?**
  _High betweenness centrality (0.180) - this node is a cross-community bridge._
- **What connects `UniqueId`, `Code style (AAA, not junior)`, `Game design (agreed)` to the rest of the system?**
  _26 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.1349206349206349 - nodes in this community are weakly interconnected._
- **Why does `PlayerController` connect `PlayerController` to `unityengine`, `Checkpoint`, `DimensionOverlapCheck`, `PlayerInteractor`, `MonoBehaviour`?**
  _High betweenness centrality (0.155) - this node is a cross-community bridge._
- **Should `PlayerController` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Why does `DimensionManager` connect `DimensionManager` to `unityengine`, `PlayerInteractor`, `MonoBehaviour`?**
  _High betweenness centrality (0.111) - this node is a cross-community bridge._
- **Should `KeyLock` be split into smaller, more focused modules?**
  _Cohesion score 0.1437908496732026 - nodes in this community are weakly interconnected._