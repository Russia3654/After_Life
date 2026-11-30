# Graph Report - After LIfe  (2026-11-30)

## Corpus Check
- 61 files · ~23,383 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 908 file(s) not represented in the graph (top: .meta 721, .asset 117, .prefab 27)

## Summary
- 1112 nodes · 1679 edges · 76 communities (50 shown, 26 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 31 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `5e79d981`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- manifest.json
- unityengine
- PressurePlate
- Door
- Enemy
- CollectibleType
- AfterLife.Interactables
- DimensionAnimation
- com.unity.ext.nunit
- HealthDisplay
- com.unity.modules.jsonserialize
- PlayerRespawn
- dependencies
- com.unity.modules.unitywebrequest
- packages-lock.json
- com.unity.render-pipelines.core
- com.unity.modules.imgui
- ChaserEnemy
- PlayerController
- com.unity.ide.rider
- com.unity.2d.tilemap
- com.unity.modules.subsystems
- AudioManager
- com.unity.modules.ui
- OrbCounter
- PauseMenu
- com.unity.ide.visualstudio
- SaveData
- com.unity.modules.physics
- com.unity.nuget.mono-cecil
- GameManager
- Collectible
- com.unity.test-framework
- com.unity.modules.animation
- com.unity.2d.common
- MonoBehaviour
- com.unity.burst
- com.unity.modules.tetgen
- com.unity.modules.uielements
- com.unity.modules.timelinefoundation
- com.unity.modules.audio
- com.unity.modules.physics2d
- com.unity.modules.xr
- KeyInventory
- KeyLock
- dependencies
- DimensionBackground
- CollectibleDisplay
- com.unity.mathematics
- com.unity.collab-proxy
- ClueDisplay
- DimensionSprite
- EnemyData
- dependencies
- ParallaxLayer
- LevelExit
- AfterLife.Data
- MemorySpot
- SpriteFlipbook
- UIDrift
- UIFlipbook
- com.unity.modules.ai
- com.unity.modules.umbra
- com.unity.modules.wind
- com.unity.modules.unityanalytics

## God Nodes (most connected - your core abstractions)
1. `SaveData` - 25 edges
2. `PlayerController` - 24 edges
3. `LevelSaver` - 23 edges
4. `Checkpoint` - 22 edges
5. `AfterLife.Interactables` - 22 edges
6. `ChaserEnemy` - 20 edges
7. `PlayerRespawn` - 20 edges
8. `GameManager` - 20 edges
9. `AfterLife.Systems` - 20 edges
10. `Collectible` - 19 edges

## Surprising Connections (you probably didn't know these)
- `Game design (agreed)` --references--> `CheckpointHint`  [INFERRED]
  CLAUDE.md → Assets/Scripts/UI/CheckpointHint.cs
- `GameManager` --references--> `Health`  [EXTRACTED]
  Assets/Scripts/Systems/GameManager.cs → Assets/Scripts/Systems/Health.cs
- `LevelSaver` --references--> `Health`  [EXTRACTED]
  Assets/Scripts/Systems/LevelSaver.cs → Assets/Scripts/Systems/Health.cs
- `HealthDisplay` --references--> `Health`  [EXTRACTED]
  Assets/Scripts/UI/HealthDisplay.cs → Assets/Scripts/Systems/Health.cs
- `PlayerRespawn` --references--> `PlayerController`  [EXTRACTED]
  Assets/Scripts/Player/PlayerRespawn.cs → Assets/Scripts/Player/PlayerController.cs

## Import Cycles
- None detected.

## Communities (76 total, 26 thin omitted)

### Community 0 - "manifest.json"
Cohesion: 0.04
Nodes (55): com.unity.2d.sprite, com.unity.2d.tilemap, com.unity.modules.animation, com.unity.modules.assetbundle, com.unity.modules.audio, com.unity.modules.director, com.unity.modules.imageconversion, com.unity.modules.imgui (+47 more)

### Community 2 - "PressurePlate"
Cohesion: 0.17
Nodes (3): PressurePlate, IsPressed, UniqueId

### Community 3 - "Door"
Cohesion: 0.11
Nodes (6): DimensionWorld, IsVisible, Door, IsOpen, UniqueId, DoorHandle

### Community 4 - "Enemy"
Cohesion: 0.12
Nodes (4): Enemy, Body, Data, PatrolEnemy

### Community 5 - "CollectibleType"
Cohesion: 0.40
Nodes (4): CollectibleType, Heart, Key, Orb

### Community 6 - "AfterLife.Interactables"
Cohesion: 0.22
Nodes (4): AfterLife.Dimensions, AfterLife.Player, AfterLife.Interactables, AfterLife.Systems

### Community 8 - "com.unity.ext.nunit"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, dependencies, com.unity.ext.nunit

### Community 10 - "com.unity.modules.jsonserialize"
Cohesion: 0.33
Nodes (6): dependencies, dependencies, depth, source, version, com.unity.modules.jsonserialize

### Community 11 - "PlayerRespawn"
Cohesion: 0.05
Nodes (12): Dimension, Light, Shadow, DimensionManager, Current, DimensionOverlapCheck, PlayerRespawn, Hazard (+4 more)

### Community 12 - "dependencies"
Cohesion: 0.04
Nodes (56): dependencies, com.unity.2d.animation, com.unity.2d.aseprite, com.unity.2d.psdimporter, com.unity.2d.sprite, com.unity.2d.spriteshape, com.unity.2d.tilemap, com.unity.2d.tilemap.extras (+48 more)

### Community 13 - "com.unity.modules.unitywebrequest"
Cohesion: 0.05
Nodes (45): dependencies, depth, source, version, dependencies, depth, source, version (+37 more)

### Community 14 - "packages-lock.json"
Cohesion: 0.05
Nodes (40): com.unity.2d.sprite, com.unity.2d.tilemap, com.unity.modules.animation, com.unity.modules.assetbundle, com.unity.modules.audio, com.unity.modules.director, com.unity.modules.imageconversion, com.unity.modules.imgui (+32 more)

### Community 15 - "com.unity.render-pipelines.core"
Cohesion: 0.06
Nodes (37): dependencies, depth, source, version, dependencies, depth, source, url (+29 more)

### Community 16 - "com.unity.modules.imgui"
Cohesion: 0.06
Nodes (33): dependencies, depth, source, version, dependencies, depth, source, version (+25 more)

### Community 17 - "ChaserEnemy"
Cohesion: 0.10
Nodes (3): ChaserEnemy, FinalRunEnemy, FollowerEnemy

### Community 18 - "PlayerController"
Cohesion: 0.08
Nodes (3): PlayerController, IsGrounded, MemoryDisplay

### Community 19 - "com.unity.ide.rider"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 20 - "com.unity.2d.tilemap"
Cohesion: 0.13
Nodes (16): dependencies, depth, dependencies, depth, source, url, version, source (+8 more)

### Community 21 - "com.unity.modules.subsystems"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, dependencies, depth, source, version (+2 more)

### Community 23 - "com.unity.modules.ui"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 24 - "OrbCounter"
Cohesion: 0.22
Nodes (4): OrbCounter, Carried, Count, Total

### Community 25 - "PauseMenu"
Cohesion: 0.08
Nodes (3): Interactable, PlayerInteractor, PauseMenu

### Community 26 - "com.unity.ide.visualstudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.visualstudio

### Community 27 - "SaveData"
Cohesion: 0.05
Nodes (24): SaveData, ActivatedIds, Blocks, CarriedOrbs, CheckpointId, CollectedIds, Dimension, HeldKeyIds (+16 more)

### Community 28 - "com.unity.modules.physics"
Cohesion: 0.08
Nodes (25): dependencies, depth, source, version, dependencies, depth, source, version (+17 more)

### Community 30 - "com.unity.nuget.mono-cecil"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.nuget.mono-cecil

### Community 31 - "GameManager"
Cohesion: 0.06
Nodes (16): GameSettings, FirstLevel, MenuSceneName, TotalOrbs, LevelData, DisplayName, LevelId, OrbCount (+8 more)

### Community 32 - "Collectible"
Cohesion: 0.25
Nodes (4): Collectible, Clue, Type, UniqueId

### Community 33 - "com.unity.test-framework"
Cohesion: 0.22
Nodes (10): dependencies, depth, dependencies, depth, source, version, source, version (+2 more)

### Community 34 - "com.unity.modules.animation"
Cohesion: 0.10
Nodes (21): dependencies, depth, source, url, version, dependencies, dependencies, depth (+13 more)

### Community 35 - "com.unity.2d.common"
Cohesion: 0.12
Nodes (17): depth, source, url, version, dependencies, depth, source, url (+9 more)

### Community 37 - "com.unity.burst"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.burst

### Community 38 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 39 - "com.unity.modules.uielements"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, url, version, depth, source, version (+2 more)

### Community 40 - "com.unity.modules.timelinefoundation"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.timelinefoundation

### Community 41 - "com.unity.modules.audio"
Cohesion: 0.11
Nodes (20): dependencies, depth, source, version, dependencies, depth, source, version (+12 more)

### Community 42 - "com.unity.modules.physics2d"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, url, version, dependencies, depth, source (+8 more)

### Community 43 - "com.unity.modules.xr"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.xr

### Community 47 - "KeyInventory"
Cohesion: 0.25
Nodes (3): KeyInventory, Count, HeldKeyIds

### Community 48 - "KeyLock"
Cohesion: 0.13
Nodes (7): GameEventChannel, KeyLock, IsUnlocked, UniqueId, Switch, IsOn, UniqueId

### Community 50 - "dependencies"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, url (+3 more)

### Community 56 - "com.unity.mathematics"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, dependencies, depth, source (+3 more)

### Community 58 - "com.unity.collab-proxy"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 61 - "EnemyData"
Cohesion: 0.29
Nodes (6): EnemyData, ContactDamage, DetectionRange, JumpVelocity, MoveSpeed, PatrolDistance

### Community 62 - "dependencies"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, depth, source, version, dependencies (+2 more)

### Community 65 - "AfterLife.Data"
Cohesion: 0.18
Nodes (4): BlockState, Id, Position, AfterLife.Data

### Community 71 - "com.unity.modules.ai"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.ai

### Community 77 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

### Community 78 - "com.unity.modules.wind"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.wind

### Community 79 - "com.unity.modules.unityanalytics"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unityanalytics

## Knowledge Gaps
- **478 isolated node(s):** `com.unity.2d.sprite`, `com.unity.2d.tilemap`, `com.unity.modules.animation`, `com.unity.modules.assetbundle`, `com.unity.modules.audio` (+473 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 643 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **26 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.ext.nunit`, `com.unity.modules.jsonserialize`, `com.unity.modules.unitywebrequest`, `packages-lock.json`, `com.unity.render-pipelines.core`, `com.unity.modules.imgui`, `com.unity.ide.rider`, `com.unity.2d.tilemap`, `com.unity.modules.subsystems`, `com.unity.modules.ui`, `com.unity.ide.visualstudio`, `com.unity.modules.physics`, `com.unity.nuget.mono-cecil`, `com.unity.test-framework`, `com.unity.modules.animation`, `com.unity.2d.common`, `com.unity.burst`, `com.unity.modules.tetgen`, `com.unity.modules.uielements`, `com.unity.modules.timelinefoundation`, `com.unity.modules.audio`, `com.unity.modules.physics2d`, `com.unity.modules.xr`, `dependencies`, `com.unity.mathematics`, `com.unity.collab-proxy`, `com.unity.modules.ai`, `com.unity.modules.umbra`, `com.unity.modules.wind`, `com.unity.modules.unityanalytics`?**
  _High betweenness centrality (0.125) - this node is a cross-community bridge._
- **What connects `com.unity.2d.sprite`, `com.unity.2d.tilemap`, `com.unity.modules.animation` to the rest of the system?**
  _478 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `manifest.json` be split into smaller, more focused modules?**
  _Cohesion score 0.03571428571428571 - nodes in this community are weakly interconnected._
- **Why does `Checkpoint` connect `SaveData` to `PlayerRespawn`, `MonoBehaviour`, `AfterLife.Interactables`?**
  _High betweenness centrality (0.025) - this node is a cross-community bridge._
- **Should `Door` be split into smaller, more focused modules?**
  _Cohesion score 0.11255411255411256 - nodes in this community are weakly interconnected._
- **Why does `ChaserEnemy` connect `ChaserEnemy` to `unityengine`?**
  _High betweenness centrality (0.024) - this node is a cross-community bridge._
- **Should `Enemy` be split into smaller, more focused modules?**
  _Cohesion score 0.11857707509881422 - nodes in this community are weakly interconnected._