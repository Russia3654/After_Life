# Graph Report - After LIfe  (2026-11-24)

## Corpus Check
- 21 files · ~34,985 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 99 file(s) not represented in the graph (top: .meta 52, .asset 37, .unity 3)

## Summary
- 152 nodes · 219 edges · 12 communities (7 shown, 5 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 4 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `121f7fe3`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- The Other Side (Unity project "After LIfe")
- unityengine
- PlayerController
- Switch
- Door
- DimensionManager
- MonoBehaviour
- DimensionOverlapCheck
- PressurePlate
- Dimension
- PlayerInteractor

## God Nodes (most connected - your core abstractions)
1. `PlayerController` - 20 edges
2. `PressurePlate` - 18 edges
3. `DimensionManager` - 13 edges
4. `Door` - 12 edges
5. `PlayerInteractor` - 12 edges
6. `DimensionOverlapCheck` - 11 edges
7. `Switch` - 9 edges
8. `Collectible` - 9 edges
9. `DimensionBackground` - 8 edges
10. `AfterLife.Interactables` - 7 edges

## Surprising Connections (you probably didn't know these)
- `Collectible` --references--> `CollectibleType`  [EXTRACTED]
  Assets/Scripts/Interactables/Collectible.cs → Assets/Scripts/Interactables/CollectibleType.cs

## Import Cycles
- None detected.

## Communities (12 total, 5 thin omitted)

### Community 0 - "The Other Side (Unity project "After LIfe")"
Cohesion: 0.29
Nodes (6): Code style (AAA, not junior), Game design (agreed), graphify, How we work (rules), Stages, The Other Side (Unity project "After LIfe")

### Community 1 - "unityengine"
Cohesion: 0.17
Nodes (4): AfterLife.Dimensions, AfterLife.Player, AfterLife.Data, AfterLife.Interactables

### Community 3 - "Switch"
Cohesion: 0.14
Nodes (4): DimensionBackground, Switch, IsOn, UniqueId

### Community 4 - "Door"
Cohesion: 0.22
Nodes (3): Door, IsOpen, UniqueId

### Community 7 - "DimensionOverlapCheck"
Cohesion: 0.12
Nodes (7): DimensionOverlapCheck, Collectible, Type, UniqueId, CollectibleType, Key, Orb

### Community 9 - "PressurePlate"
Cohesion: 0.14
Nodes (4): GameEventChannel, PressurePlate, IsPressed, UniqueId

### Community 10 - "Dimension"
Cohesion: 0.50
Nodes (3): Dimension, Light, Shadow

## Knowledge Gaps
- **20 isolated node(s):** `UniqueId`, `IsOpen`, `UniqueId`, `IsPressed`, `Code style (AAA, not junior)` (+15 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 66 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **5 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PressurePlate` connect `PressurePlate` to `unityengine`, `Switch`, `MonoBehaviour`, `DimensionOverlapCheck`?**
  _High betweenness centrality (0.240) - this node is a cross-community bridge._
- **What connects `UniqueId`, `IsOpen`, `UniqueId` to the rest of the system?**
  _20 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Switch` be split into smaller, more focused modules?**
  _Cohesion score 0.14166666666666666 - nodes in this community are weakly interconnected._
- **Why does `PlayerController` connect `PlayerController` to `unityengine`, `PlayerInteractor`, `MonoBehaviour`, `DimensionOverlapCheck`?**
  _High betweenness centrality (0.200) - this node is a cross-community bridge._
- **Should `DimensionOverlapCheck` be split into smaller, more focused modules?**
  _Cohesion score 0.12380952380952381 - nodes in this community are weakly interconnected._
- **Why does `DimensionManager` connect `DimensionManager` to `unityengine`, `PlayerInteractor`, `MonoBehaviour`?**
  _High betweenness centrality (0.137) - this node is a cross-community bridge._
- **Should `PressurePlate` be split into smaller, more focused modules?**
  _Cohesion score 0.14285714285714285 - nodes in this community are weakly interconnected._