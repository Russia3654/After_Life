# Graph Report - After LIfe  (2026-11-30)

## Corpus Check
- 66 files · ~25,593 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 963 file(s) not represented in the graph (top: .meta 764, .asset 128, .prefab 28)

## Summary
- 1177 nodes · 1806 edges · 91 communities (60 shown, 31 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 34 edges (avg confidence: 0.85)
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
- DimensionManager
- DimensionAnimation
- IntroCutscene
- LevelSaver
- com.unity.modules.androidjni
- Health
- dependencies
- dependencies
- packages-lock.json
- com.unity.render-pipelines.core
- com.unity.settings-manager
- ChaserEnemy
- PlayerController
- com.unity.ext.nunit
- com.unity.2d.tilemap
- com.unity.modules.jsonserialize
- AudioManager
- com.unity.modules.imgui
- OrbCounter
- PlayerInteractor
- SaveData
- Checkpoint
- com.unity.modules.physics
- com.unity.nuget.mono-cecil
- SoulEatenScreen
- Collectible
- com.unity.test-framework
- com.unity.2d.sprite
- com.unity.2d.common
- WindowStalker
- com.unity.burst
- com.unity.modules.tetgen
- com.unity.modules.uielements
- com.unity.modules.timelinefoundation
- com.unity.modules.animation
- com.unity.modules.physics2d
- Dimension
- com.unity.mathematics
- FinalRunEnemy
- SaveSystem
- KeyInventory
- KeyLock
- com.unity.splines
- com.unity.ugui
- DimensionBackground
- CollectibleDisplay
- com.unity.modules.audio
- com.unity.modules.imageconversion
- com.unity.modules.terrain
- dependencies
- PushableBlock
- com.unity.collab-proxy
- ClueDisplay
- DimensionSprite
- EnemyData
- dependencies
- MonoBehaviour
- LevelExit
- BlockState
- MemorySpot
- SpriteFlipbook
- RunTries
- UIDrift
- UIFlipbook
- com.unity.modules.ai
- PatrolEnemy
- DarknessZone
- After Life (Unity project folder "After LIfe")
- com.unity.2d.psdimporter
- com.unity.modules.umbra
- com.unity.modules.wind
- com.unity.modules.unitywebrequest
- StompShake
- RunTriesDisplay
- com.unity.modules.particlesystem
- com.unity.modules.unitywebrequestaudio
- FollowerEnemy
- com.unity.modules.unitywebrequesttexture

## God Nodes (most connected - your core abstractions)
1. `SaveData` - 27 edges
2. `Checkpoint` - 24 edges
3. `PlayerController` - 24 edges
4. `AfterLife.Systems` - 24 edges
5. `LevelSaver` - 24 edges
6. `AfterLife.Interactables` - 23 edges
7. `SoulEatenScreen` - 23 edges
8. `Health` - 22 edges
9. `GameManager` - 21 edges
10. `ChaserEnemy` - 20 edges

## Surprising Connections (you probably didn't know these)
- `Game design (agreed)` --references--> `CheckpointHint`  [INFERRED]
  CLAUDE.md → Assets/Scripts/UI/CheckpointHint.cs
- `SaveData` --references--> `BlockState`  [EXTRACTED]
  Assets/Scripts/Data/SaveData.cs → Assets/Scripts/Data/BlockState.cs
- `Enemy` --references--> `EnemyData`  [EXTRACTED]
  Assets/Scripts/Enemies/Enemy.cs → Assets/Scripts/Data/EnemyData.cs
- `Door` --references--> `GameEventChannel`  [EXTRACTED]
  Assets/Scripts/Interactables/Door.cs → Assets/Scripts/Data/GameEventChannel.cs
- `PressurePlate` --references--> `GameEventChannel`  [EXTRACTED]
  Assets/Scripts/Interactables/PressurePlate.cs → Assets/Scripts/Data/GameEventChannel.cs

## Import Cycles
- None detected.

## Communities (91 total, 31 thin omitted)

### Community 0 - "manifest.json"
Cohesion: 0.04
Nodes (55): com.unity.2d.sprite, com.unity.2d.tilemap, com.unity.modules.animation, com.unity.modules.assetbundle, com.unity.modules.audio, com.unity.modules.director, com.unity.modules.imageconversion, com.unity.modules.imgui (+47 more)

### Community 1 - "unityengine"
Cohesion: 0.08
Nodes (7): AfterLife.UI, AfterLife.Dimensions, AfterLife.Enemies, AfterLife.Player, AfterLife.Data, AfterLife.Interactables, AfterLife.Systems

### Community 2 - "PressurePlate"
Cohesion: 0.17
Nodes (3): PressurePlate, IsPressed, UniqueId

### Community 3 - "Door"
Cohesion: 0.22
Nodes (4): Door, IsOpen, UniqueId, DoorHandle

### Community 4 - "Enemy"
Cohesion: 0.19
Nodes (3): Enemy, Body, Data

### Community 5 - "CollectibleType"
Cohesion: 0.33
Nodes (5): CollectibleType, Heart, Key, Orb, Ring

### Community 6 - "DimensionManager"
Cohesion: 0.09
Nodes (3): DimensionManager, Current, PauseMenu

### Community 10 - "com.unity.modules.androidjni"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.androidjni

### Community 11 - "Health"
Cohesion: 0.06
Nodes (10): DimensionOverlapCheck, PlayerRespawn, Hazard, Health, Current, IsDead, IsFull, LastDeathLines (+2 more)

### Community 12 - "dependencies"
Cohesion: 0.04
Nodes (56): dependencies, com.unity.2d.animation, com.unity.2d.aseprite, com.unity.2d.psdimporter, com.unity.2d.sprite, com.unity.2d.spriteshape, com.unity.2d.tilemap, com.unity.2d.tilemap.extras (+48 more)

### Community 13 - "dependencies"
Cohesion: 0.14
Nodes (15): dependencies, depth, source, version, dependencies, depth, source, version (+7 more)

### Community 14 - "packages-lock.json"
Cohesion: 0.05
Nodes (40): com.unity.2d.sprite, com.unity.2d.tilemap, com.unity.modules.animation, com.unity.modules.assetbundle, com.unity.modules.audio, com.unity.modules.director, com.unity.modules.imageconversion, com.unity.modules.imgui (+32 more)

### Community 15 - "com.unity.render-pipelines.core"
Cohesion: 0.07
Nodes (30): dependencies, depth, source, version, depth, source, version, dependencies (+22 more)

### Community 16 - "com.unity.settings-manager"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, url (+9 more)

### Community 19 - "com.unity.ext.nunit"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, url (+3 more)

### Community 20 - "com.unity.2d.tilemap"
Cohesion: 0.14
Nodes (15): dependencies, depth, dependencies, depth, source, url, version, source (+7 more)

### Community 21 - "com.unity.modules.jsonserialize"
Cohesion: 0.13
Nodes (16): dependencies, dependencies, depth, source, version, dependencies, depth, source (+8 more)

### Community 23 - "com.unity.modules.imgui"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 24 - "OrbCounter"
Cohesion: 0.22
Nodes (5): OrbCounter, Carried, Count, HasRing, Total

### Community 25 - "PlayerInteractor"
Cohesion: 0.09
Nodes (3): Interactable, PlayerInteractor, MemoryDisplay

### Community 26 - "SaveData"
Cohesion: 0.15
Nodes (12): SaveData, ActivatedIds, Blocks, CarriedOrbs, CheckpointId, CollectedIds, Dimension, HasRing (+4 more)

### Community 27 - "Checkpoint"
Cohesion: 0.12
Nodes (5): Checkpoint, IsReached, RespawnPosition, UniqueId, CheckpointHint

### Community 28 - "com.unity.modules.physics"
Cohesion: 0.13
Nodes (15): dependencies, depth, source, version, dependencies, depth, source, version (+7 more)

### Community 30 - "com.unity.nuget.mono-cecil"
Cohesion: 0.29
Nodes (7): dependencies, dependencies, depth, source, url, version, com.unity.nuget.mono-cecil

### Community 31 - "SoulEatenScreen"
Cohesion: 0.06
Nodes (13): GameSettings, FirstLevel, MenuSceneName, RunRetries, TotalOrbs, LevelData, DisplayName, LevelId (+5 more)

### Community 32 - "Collectible"
Cohesion: 0.23
Nodes (4): Collectible, Clue, Type, UniqueId

### Community 33 - "com.unity.test-framework"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, url, version, dependencies, depth, dependencies (+8 more)

### Community 34 - "com.unity.2d.sprite"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, dependencies, depth, source (+3 more)

### Community 35 - "com.unity.2d.common"
Cohesion: 0.18
Nodes (11): depth, source, url, version, dependencies, depth, source, url (+3 more)

### Community 37 - "com.unity.burst"
Cohesion: 0.12
Nodes (17): dependencies, dependencies, depth, source, version, depth, source, version (+9 more)

### Community 38 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 39 - "com.unity.modules.uielements"
Cohesion: 0.13
Nodes (15): dependencies, depth, source, url, version, depth, source, version (+7 more)

### Community 40 - "com.unity.modules.timelinefoundation"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.timelinefoundation

### Community 41 - "com.unity.modules.animation"
Cohesion: 0.14
Nodes (15): dependencies, depth, source, version, dependencies, depth, source, version (+7 more)

### Community 42 - "com.unity.modules.physics2d"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 43 - "Dimension"
Cohesion: 0.18
Nodes (5): Dimension, Light, Shadow, DimensionWorld, IsVisible

### Community 44 - "com.unity.mathematics"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 46 - "SaveSystem"
Cohesion: 0.27
Nodes (3): SaveSystem, FilePath, HasSave

### Community 47 - "KeyInventory"
Cohesion: 0.25
Nodes (3): KeyInventory, Count, HeldKeyIds

### Community 48 - "KeyLock"
Cohesion: 0.16
Nodes (7): GameEventChannel, KeyLock, IsUnlocked, UniqueId, Switch, IsOn, UniqueId

### Community 49 - "com.unity.splines"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, depth, source, url, version (+2 more)

### Community 50 - "com.unity.ugui"
Cohesion: 0.20
Nodes (10): depth, source, version, dependencies, depth, source, url, version (+2 more)

### Community 53 - "com.unity.modules.audio"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, dependencies, depth, source, version (+2 more)

### Community 54 - "com.unity.modules.imageconversion"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, dependencies, depth, source, version (+2 more)

### Community 55 - "com.unity.modules.terrain"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, dependencies, depth, source, version (+2 more)

### Community 56 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.aseprite

### Community 58 - "com.unity.collab-proxy"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 61 - "EnemyData"
Cohesion: 0.29
Nodes (7): EnemyData, ContactDamage, CostsRunTry, DetectionRange, JumpVelocity, MoveSpeed, PatrolDistance

### Community 62 - "dependencies"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, depth, source, version, dependencies (+2 more)

### Community 65 - "BlockState"
Cohesion: 0.50
Nodes (3): BlockState, Id, Position

### Community 68 - "RunTries"
Cohesion: 0.25
Nodes (4): RunTries, IsRunning, Left, Used

### Community 71 - "com.unity.modules.ai"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.ai

### Community 74 - "After Life (Unity project folder "After LIfe")"
Cohesion: 0.29
Nodes (6): After Life (Unity project folder "After LIfe"), Code style (AAA, not junior), Game design (agreed), graphify, How we work (rules), Stages

### Community 75 - "com.unity.2d.psdimporter"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.psdimporter

### Community 77 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

### Community 78 - "com.unity.modules.wind"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.wind

### Community 79 - "com.unity.modules.unitywebrequest"
Cohesion: 0.20
Nodes (10): dependencies, depth, source, version, dependencies, depth, source, version (+2 more)

### Community 87 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

### Community 88 - "com.unity.modules.unitywebrequestaudio"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequestaudio

### Community 90 - "com.unity.modules.unitywebrequesttexture"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequesttexture

## Knowledge Gaps
- **489 isolated node(s):** `Id`, `Position`, `CostsRunTry`, `ContactDamage`, `MoveSpeed` (+484 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 673 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **31 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.modules.androidjni`, `dependencies`, `packages-lock.json`, `com.unity.render-pipelines.core`, `com.unity.settings-manager`, `com.unity.ext.nunit`, `com.unity.2d.tilemap`, `com.unity.modules.jsonserialize`, `com.unity.modules.imgui`, `com.unity.modules.physics`, `com.unity.nuget.mono-cecil`, `com.unity.test-framework`, `com.unity.2d.sprite`, `com.unity.2d.common`, `com.unity.burst`, `com.unity.modules.tetgen`, `com.unity.modules.uielements`, `com.unity.modules.timelinefoundation`, `com.unity.modules.animation`, `com.unity.modules.physics2d`, `com.unity.mathematics`, `com.unity.splines`, `com.unity.ugui`, `com.unity.modules.audio`, `com.unity.modules.imageconversion`, `com.unity.modules.terrain`, `dependencies`, `com.unity.collab-proxy`, `com.unity.modules.ai`, `com.unity.2d.psdimporter`, `com.unity.modules.umbra`, `com.unity.modules.wind`, `com.unity.modules.unitywebrequest`, `com.unity.modules.particlesystem`, `com.unity.modules.unitywebrequestaudio`, `com.unity.modules.unitywebrequesttexture`?**
  _High betweenness centrality (0.110) - this node is a cross-community bridge._
- **What connects `Id`, `Position`, `CostsRunTry` to the rest of the system?**
  _489 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `manifest.json` be split into smaller, more focused modules?**
  _Cohesion score 0.03571428571428571 - nodes in this community are weakly interconnected._
- **Why does `Enemy` connect `Enemy` to `unityengine`, `PatrolEnemy`, `.ResetToStart`, `FinalRunEnemy`, `ChaserEnemy`, `FollowerEnemy`, `EnemyData`, `MonoBehaviour`?**
  _High betweenness centrality (0.063) - this node is a cross-community bridge._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.0763963963963964 - nodes in this community are weakly interconnected._
- **Why does `MemoryDisplay` connect `PlayerInteractor` to `unityengine`, `MonoBehaviour`?**
  _High betweenness centrality (0.030) - this node is a cross-community bridge._
- **Should `DimensionManager` be split into smaller, more focused modules?**
  _Cohesion score 0.09333333333333334 - nodes in this community are weakly interconnected._