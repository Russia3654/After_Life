# Graph Report - After LIfe  (2026-11-23)

## Corpus Check
- 12 files · ~33,264 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 84 file(s) not represented in the graph (top: .meta 40, .asset 34, .unity 3)

## Summary
- 67 nodes · 87 edges · 8 communities (2 shown, 6 thin omitted)
- Extraction: 100% EXTRACTED · 0% INFERRED · 0% AMBIGUOUS
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `6a010e27`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- The Other Side (Unity project "After LIfe")
- DimensionManager.cs
- PlayerController
- DimensionManager
- DimensionWorld
- DimensionOverlapCheck

## God Nodes (most connected - your core abstractions)
1. `PlayerController` - 20 edges
2. `DimensionManager` - 13 edges
3. `DimensionOverlapCheck` - 10 edges
4. `DimensionWorld` - 6 edges
5. `The Other Side (Unity project "After LIfe")` - 6 edges
6. `AfterLife.Dimensions` - 4 edges
7. `Dimension` - 3 edges
8. `Code style (AAA, not junior)` - 1 edges
9. `Game design (agreed)` - 1 edges
10. `graphify` - 1 edges

## Surprising Connections (you probably didn't know these)
- `DimensionManager` --inherits--> `MonoBehaviour`  [EXTRACTED]
  Assets/Scripts/Dimensions/DimensionManager.cs →   _Bridges community 7 → community 5_
- `DimensionWorld` --inherits--> `MonoBehaviour`  [EXTRACTED]
  Assets/Scripts/Dimensions/DimensionWorld.cs →   _Bridges community 7 → community 6_
- `PlayerController` --inherits--> `MonoBehaviour`  [EXTRACTED]
  Assets/Scripts/Player/PlayerController.cs →   _Bridges community 7 → community 2_
- `PlayerController` --references--> `InputAction`  [EXTRACTED]
  Assets/Scripts/Player/PlayerController.cs →   _Bridges community 2 → community 5_
- `PlayerController` --references--> `Rigidbody2D`  [EXTRACTED]
  Assets/Scripts/Player/PlayerController.cs →   _Bridges community 2 → community 3_

## Import Cycles
- None detected.

## Communities (8 total, 6 thin omitted)

### Community 0 - "The Other Side (Unity project "After LIfe")"
Cohesion: 0.29
Nodes (6): Code style (AAA, not junior), Game design (agreed), graphify, How we work (rules), Stages, The Other Side (Unity project "After LIfe")

### Community 1 - "DimensionManager.cs"
Cohesion: 0.19
Nodes (5): Dimension, Light, Shadow, AfterLife.Dimensions, AfterLife.Player

## Knowledge Gaps
- **10 isolated node(s):** `Code style (AAA, not junior)`, `Game design (agreed)`, `graphify`, `How we work (rules)`, `Stages` (+5 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 31 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **6 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PlayerController` connect `PlayerController` to `DimensionManager.cs`, `.Awake`, `.Update`, `DimensionManager`, `DimensionOverlapCheck`?**
  _High betweenness centrality (0.403) - this node is a cross-community bridge._
- **What connects `Code style (AAA, not junior)`, `Game design (agreed)`, `graphify` to the rest of the system?**
  _10 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Why does `DimensionManager` connect `DimensionManager` to `DimensionManager.cs`, `DimensionOverlapCheck`?**
  _High betweenness centrality (0.301) - this node is a cross-community bridge._
- **Why does `DimensionOverlapCheck` connect `DimensionOverlapCheck` to `DimensionManager.cs`?**
  _High betweenness centrality (0.222) - this node is a cross-community bridge._