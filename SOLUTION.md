# DungeonHackPlayTime Solution Notes

## Overview

`DungeonHackPlayTime` is an experimental .NET Framework solution for Direct3D, software rendering, ray casting, procedural maze generation, map editing, and classic game-data parsing. The repository mixes active runnable demos, shared rendering infrastructure, editor experiments, imported/reference libraries, and backup or migration material.

The most active path at the moment is the SharpDX-based shared engine in `FunAndGamesWithSlimDX`, consumed by `MazeEditor`, `Conway`, `WorldEditor`, and several editor/runtime experiments. `Caster` is a separate Wolfenstein-style ray-casting project with its own asset pipeline and renderer.

## Technology Stack

- Language: C#
- Main target framework: .NET Framework 4.8 / `net48`
- Graphics: SharpDX Direct3D 11, SharpDX DXGI, SharpDX D3DCompiler, Direct2D/DirectWrite in selected paths
- UI: Windows Forms and WPF
- Geometry/assets: AssimpNet, Poly2Tri, custom mesh/sector/grid systems
- Build style: mix of legacy non-SDK `.csproj` projects (MSBuild + `packages.config`) and newer SDK-style projects
- Packages: `nuget.config` points `repositoryPath` at the repo-local `packages\` folder, which is git-ignored. Restore with `nuget.exe restore DungeonHackPlayTime.sln` (or `msbuild -restore`) before the first build.
- Full solution validation (legacy WPF/WinForms projects need Visual Studio MSBuild, not `dotnet build`):

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" .\DungeonHackPlayTime.sln -restore -m
```

- Single-project validation used recently:

```powershell
dotnet build .\MazeEditor\MazeEditor.csproj /property:GenerateFullPaths=true /consoleloggerparameters:NoSummary
```

Release validation:

```powershell
dotnet build .\MazeEditor\MazeEditor.csproj -c Release /property:GenerateFullPaths=true /consoleloggerparameters:NoSummary
```

## Current Build/Runtime Status

All 12 projects in `DungeonHackPlayTime.sln` build in both Debug and Release with Visual Studio MSBuild after a package restore: DungeonHack, MeshCreator, MapEditor, Geometry, GameData, Poly2Tri, MazeEditor, Conway, WorldEditor, Caster, DoomCast, EyeOfTheBeholder. `DoomCast` and `EyeOfTheBeholder` target `net8.0` (they use ranges, `required` members and `ReadExactly`, which `net48` cannot compile). The unused deferred/shadow/point-light/sprite code (`GBuffer`, `ShadowMap`, `ShadowShader`, `PointLightShader`, `SpriteShader` and their shaders) has been removed. `log4net` in MapEditor is now 3.6.0 (fixes the Dependabot alerts) and is listed in `packages.config`.

`MapEditor` previously referenced SharpDX and AssimpNet from `..\..\nugetrepositories` (outside the repo); it now uses `..\packages` like the other projects. `DungeonHack` now writes to `bin\Debug`/`bin\Release` instead of `..\..\build`.

`MazeEditor` and the shared `DungeonHack` engine have been actively repaired and optimized. Both Debug and Release builds passed during the recent work, with existing warning noise in shared engine files.

Recent runtime smoke test:

```text
MazeEditor Release: starts and shows MainWindow
```

Known warning theme: unused fields and unassigned sprite shader struct fields. These warnings appear pre-existing and are not currently blocking runtime validation.

## Architecture Summary

```mermaid
graph TD
    Solution[DungeonHackPlayTime.sln]
    Engine[FunAndGamesWithSlimDX / DungeonHack.dll]
    Maze[MazeEditor]
    World[WorldEditor]
    Conway[Conway]
    Map[MapEditor]
    Mesh[MeshCreator]
    GameData[GameData]
    Geometry[Geometry]
    Poly[Poly2Tri]
    Caster[Caster]
    Doom[DoomCast]
    EOB[EyeOfTheBeholder]

    Solution --> Engine
    Solution --> Maze
    Solution --> World
    Solution --> Conway
    Solution --> Map
    Solution --> Mesh
    Solution --> GameData
    Solution --> Geometry
    Solution --> Poly
    Solution --> Caster
    Solution --> Doom
    Solution --> EOB

    Maze --> Engine
    Conway --> Engine
    World --> Engine
    World --> GameData
    World --> Mesh
    World --> Geometry
    World --> Poly
```

## Core Engine: FunAndGamesWithSlimDX / DungeonHack

Path: `FunAndGamesWithSlimDX/DungeonHack.csproj`

Despite the folder name, this is primarily a SharpDX-based Direct3D 11 engine library. It builds as `DungeonHack.dll` and provides camera/input, render loops, Direct3D resource management, shaders, polygon rendering, octree/quadtree traversal, collision, lights, sprites, projectiles, sound scaffolding, and supporting entity classes.

Technical areas:

- `DirectX/Renderer.cs`: swap chain, render target, depth stencil, deferred contexts, rasterizer/blend/depth state.
- `DirectX/LightShader.cs`: main lit textured shader pipeline, normal/specular/displacement map bindings, per-frame and per-object constant buffers.
- `Renderers/PolygonRenderer.cs`: polygon draw submission, deferred command-list finalization/execution.
- `Octree/OcTreeRenderer.cs`: octree traversal and visible polygon collection.
- `OcclusionCulling/DepthBuffer.cs`: software depth buffer for optional occlusion culling.
- `CollisionDetection/OcTreeCollisionDetector.cs`: camera/wall collision over octree nodes.
- `Engine/Camera.cs` and `Engine/CameraEngine.cs`: movement, render loop integration, input state.

Recent improvements:

- Fixed `BufferFactory` upload stream disposal and 16-bit index buffer sizing.
- Fixed `Renderer` depth state correctness and resource lifetime on resize/dispose.
- Gated debug D3D device and shader flags behind `DEBUG`; Release uses optimized shader flags.
- Replaced per-frame octree `Task` allocation with `Parallel.For` while preserving octant partitioning.
- Split `LightShader` object constant buffers by deferred context to remove a hot-path global lock.
- Reused octree polygon de-duplication `HashSet` instead of allocating it per frame.
- Fixed `Polygon.TransformToWorld()` world-vector assignment.
- Reduced software occlusion allocations by avoiding per-triangle arrays in depth rasterization.

Strong points:

- Useful experimental Direct3D 11 playground with real features: deferred contexts, command lists, normal mapping, octree traversal, software occlusion, collision, sprites, lights, and editor/runtime reuse.
- Engine is already modular enough that multiple applications can share it.
- The octree path supports parent-retained polygons, which is important for larger batched geometry.
- Recent resource lifetime fixes make it safer to iterate without silently leaking GPU objects.

Improvement points:

- Align renderer deferred-context count with actual render worker count. `Engine.Initialize()` still initializes many contexts compared with the octree renderer's active worker count.
- Continue batching static geometry by texture/material/type to reduce one-polygon-one-draw overhead.
- Add explicit render-pass state restore helpers if shadow, deferred or point-light passes are reintroduced.
- Improve adapter selection; current behavior still favors adapter `1` when more than one adapter exists.
- Dispose remaining shader/pass resources consistently across all DirectX helper classes.
- Consider replacing software occlusion with a measured GPU or hierarchical-Z approach, or keep it disabled unless profiling proves value.
- Clean warnings and dead fields to make real warnings visible.

### Colour pipeline (LightTexture.hlsl)

- Diffuse textures are loaded as `R8G8B8A8_UNorm_SRGB` with CPU-generated full mip chains (averaged in linear space); normal/specular/displacement maps stay linear. Alpha is straight (not premultiplied).
- The swap-chain buffer stays `R8G8B8A8_UNorm`, but the main render target view is `R8G8B8A8_UNorm_SRGB`, so the shader works in linear space (no manual `rgb*rgb` gamma).
- `LightShader` uses anisotropic (16x) samplers with unrestricted LOD, bound to explicit slots: PS `s0` diffuse, `s1` normal, `s2` specular, DS `s3` displacement.
- Normals use a cofactor (inverse-transpose) matrix; tangents are rotated without translation and tangent `w` is the bitangent handedness. Specular exponent is `max(material.Specular.w, 1)` for all light types and ambient is added once per pixel from directional light 0.

### Rendering performance notes (LightShader)

- Only surfaces drawn with displacement (floors/ceilings/other non-wall polygons) use the HS/DS patch path; walls use a plain `TriangleList` VS/PS path. The pipeline mode is cached per context and reset each frame in `UpdateFrameConstantBuffers`. `InsideTess` is the average edge factor and `gMinTessFactor` is 1.
- `cbPerObject` (b0) is just world matrix + material + blend + displacement flag, a Dynamic buffer updated with `Map(WriteDiscard)`. View and view-projection matrices live in `cbPerFrame` (b1). All matrices are uploaded untransposed and declared `row_major` in HLSL.
- `LightEngine` tracks the number of active point/spot lights; the pixel shader loops only to `numPointLights`/`numSpotLights` from `cbPerFrame`.
- Benchmark hooks: set `DUNGEONHACK_SEED=<int>` for a deterministic maze and `DUNGEONHACK_NOVSYNC=1` to uncap frame rate.
- Draw order: each visible-polygon list is sorted in place (`PolygonRenderer.SortForRendering`) by pipeline mode (displaced vs wall), texture, then material to cut rebinds (~270-290 -> ~340-370 FPS in the seeded Release benchmark). All sorted polygons are opaque; transparent sprites draw afterwards.
- Shaders: `LightTexture.hlsl` is precompiled with fxc by the `CompileDungeonHackShaders` target in `DungeonHack.Assets.targets` into `Shaders\LightTexture.{vs,ps,hs,ds}.cso` (shader errors fail the build). `LightShader` loads the .cso when present and up to date, otherwise compiles the .hlsl at runtime.
- The duplicate `Renderer/` folder and the uncompiled `SoftwareRenderer` copies were removed; the live renderers are in `Renderers/`.
- Not done: merging geometry into shared vertex/index buffers (every polygon owns its own buffers, so it needs a geometry rebuild).

## MazeEditor

Path: `MazeEditor/MazeEditor.csproj`

`MazeEditor` is a WPF maze-generation and 3D preview application. It generates procedural dungeon grids, displays a 2D WPF preview, converts filled grid cells into floor/ceiling/wall polygons, builds an octree, and runs a SharpDX first-person preview using the shared `DungeonHack` engine.

Technical areas:

- `MainWindow.xaml.cs`: WPF entry points, maze creation, dungeon entry, octree setup.
- `CorridorCreator.cs`: growing-tree maze/corridor generation and placement helpers.
- `DungeonView.cs`: WPF 2D preview rendering.
- `GridPolygonBuilder.cs`: grid-to-3D polygon conversion and texture coordinate generation.
- `MazeRunner.cs`: active 3D runtime, resources, lights, octree renderer/collision setup.

Recent improvements:

- Repaired WPF project build under modern `dotnet build` by importing WinFX targets correctly.
- Removed the main-path QuadTree build; MazeEditor now uses the octree path.
- Made resource lookup portable through application/resource paths.
- Improved generation performance by removing non-visual sleep and adding placement caching.
- Reduced 2D preview element churn by drawing row spans instead of one rectangle per cell.
- Batched floor, ceiling, and wall geometry into spans.
- Fixed texture tiling after batching so textures repeat instead of stretching.
- Fixed wall collision after batching by checking octree ancestors and padding flat wall bounding boxes.
- Added vertical collision tolerance so camera height changes do not bypass wall collision.
- Removed randomized ceiling height drift that caused ceiling geometry gaps.
- Re-enabled normal mapping.

Strong points:

- Good end-to-end testbed for the shared engine: procedural geometry, textures, normal maps, lights, collision, octree traversal, and WPF tooling all meet in one app.
- The current geometry batching greatly reduces polygon count versus cell-by-cell construction.
- Collision now accounts for batched wall spans retained at octree parent nodes.

Improvement points:

- Move long-running generation and scene build work off the WPF UI thread.
- Add deterministic seed controls and save/load support for generated mazes.
- Add runtime toggles for normal maps, occlusion culling, collision debug, and bounding-box visualization.
- Add automated smoke tests around grid-to-geometry generation, especially UV tiling and collision boxes.
- Consider replacing WPF canvas preview with a virtualized or retained drawing surface if larger mazes become common.

## Caster

Path: `Caster/Caster.csproj`

`Caster` is a Wolfenstein-style ray-casting and asset-extraction experiment. It reads Wolfenstein 3D map/pic/sprite resources, builds map data and textures, and displays a first-person renderer separate from the shared `DungeonHack` engine path.

Technical areas:

- `CasterEngine.cs`: ray-casting renderer and main runtime.
- `WolfRunner.cs`: application runner and configuration.
- `MapLoader.cs`, `Map.cs`: Wolfenstein map loading.
- `PicLoader.cs`, `SpriteLoader.cs`, `VGAToPPM.cs`, `WolfPalette.cs`: asset decoding and conversion.
- `MapPolygonBuilder.cs`: conversion into polygon-style data for some 3D paths.

Recent status:

- Asset availability was checked previously and the project could find expected textures/sprites/maps.
- Existing flat wall bounding-box padding in `MapPolygonBuilder` became a useful pattern for MazeEditor collision fixes.

Strong points:

- Contains a concrete classic-game asset pipeline and renderer rather than synthetic test data only.
- Useful comparison point for texture tiling, wall collision thickness, and map-derived geometry.

Improvement points:

- Separate asset extraction/conversion from rendering runtime.
- Add clear asset-path diagnostics when Wolfenstein files are missing.
- Profile ray-casting hot loops and reduce per-frame allocations.
- Consolidate duplicated concepts with the shared engine where practical, or explicitly keep this as a standalone renderer.

## Conway

Path: `Conway/Conway.csproj`

`Conway` is a SharpDX-based Conway's Game of Life visualization. It references the shared `DungeonHack` engine and uses Direct2D/Direct3D dependencies for display.

Technical areas:

- `ConwayEngine.cs`: simulation/rendering loop.
- `Cell.cs`: cell state.
- `Program.cs`: entry point.

Strong points:

- Simple visual workload for engine/display experiments.
- Good candidate for testing 2D rendering, timing, and basic render-loop stability.

Improvement points:

- Ensure command-line and working-directory startup are reliable.
- Add controls for grid size, random seed, pause/step, and simulation speed.
- Consider decoupling simulation updates from frame rendering.

## WorldEditor

Path: `WorldEditor/WorldEditor.csproj`

`WorldEditor` is an SDK-style Windows Forms `net48` editor that references the shared engine plus `GameData`, `MeshCreator`, `Poly2Tri`, and `Geometry`. It appears intended as a broader scene/world authoring tool.

Technical areas:

- Depends on the main SharpDX engine.
- Pulls in triangulation, mesh creation, geometry helpers, and game data.
- Uses SharpDX packages via `PackageReference`, unlike many legacy projects in the solution.

Strong points:

- More modern SDK-style project format.
- Good candidate to become the central tooling app if stabilized.
- Brings together the solution's geometry, mesh, and data components.

Improvement points:

- The workspace build task for `WorldEditor` was failing earlier; it should be revisited after shared fixes.
- Document its intended workflow and data model.
- Remove or isolate dependencies that are not needed for first-run editor behavior.
- Add startup diagnostics for resource/config issues.

## MapEditor

Path: `MapEditor/MapEditor.csproj`

`MapEditor` is a WPF editor for map sectors, wall/floor segments, rooms, grids, and player placement. It uses SharpDX/SlimDX references and a legacy WPF project style.

Technical areas:

- Segment editors: wall/floor/room/sector editing classes.
- WPF windows and XAML UI.
- References AssimpNet, log4net, SharpDX, SlimDX, and Win2D native props.

Strong points:

- Contains richer editing concepts than MazeEditor: sectors, segments, rooms, grid/player tools.
- Could serve as the design surface for authored levels rather than generated mazes.

Improvement points:

- Modernize or simplify the WPF/MVVM structure.
- Clarify whether SlimDX dependencies are still required.
- Reconcile overlap with `MazeEditor` and `WorldEditor`.
- Add validation for sector/segment consistency and texture coordinate generation.

## MeshCreator

Path: `MeshCreator/MeshCreator.csproj`

`MeshCreator` is a small console project using AssimpNet and SlimDX references. It is likely intended for mesh import/conversion experiments.

Strong points:

- Focused role as a mesh conversion/import sandbox.
- Can be used by `WorldEditor` as a supporting tool/library.

Improvement points:

- Convert to a library if it is mainly consumed by `WorldEditor`.
- Document supported input/output formats.
- Remove stale SlimDX usage if SharpDX has replaced it elsewhere.
- Add command-line help and deterministic output paths.

## GameData

Path: `GameData/GameData.csproj`

`GameData` is a solution project referenced by `WorldEditor`. It likely contains domain objects or serialized data structures for worlds/maps/entities.

Strong points:

- Separating editor/runtime data from rendering code is a healthy boundary.

Improvement points:

- Document the data model and serialization format.
- Add schema/versioning if levels or assets are saved to disk.
- Keep this project free of rendering dependencies where possible.

## Geometry

Path: `Project1/Geometry.csproj`

`Geometry` is a helper project referenced by `WorldEditor`. Based on its name and solution position, it likely contains computational geometry primitives or algorithms.

Strong points:

- Isolating geometry operations supports reuse by editors and mesh generation.

Improvement points:

- Rename `Project1` to match the project identity.
- Add tests for geometric predicates, triangulation boundaries, and degenerate cases.
- Keep dependencies minimal and rendering-agnostic.

## Poly2Tri

Path: `poly2tri-cs-master/Poly2Tri.csproj`

`Poly2Tri` is an imported triangulation library used by `WorldEditor` and likely geometry/mesh pipelines.

Strong points:

- Proven triangulation library avoids hand-rolled polygon triangulation.
- Useful for sector/room/mesh generation.

Improvement points:

- Treat as third-party/vendor code and avoid unrelated edits.
- Consider moving under a clear `external/` or `vendor/` folder.
- Pin provenance/version and document any local modifications.

## DoomCast

Path: `DoomCast/DoomCast.csproj`

`DoomCast` is an SDK-style `net48` console project around Doom WAD/BSP-style data structures.

Technical areas:

- `WadReader.cs`
- `LineDef.cs`, `SideDef.cs`, `Sector.cs`, `Vertex.cs`, `Segment.cs`, `SubSector.cs`, `Node.cs`, `Blockmap.cs`, `Thing.cs`

Strong points:

- Good foundation for Doom-format parsing and BSP/sector experiments.
- Data model is explicit and compact.

Improvement points:

- Add sample WAD loading diagnostics and validation output.
- Add tests for lump parsing and endian/offset handling.
- Decide whether this feeds the shared engine, the map editor, or remains a standalone parser.

## EyeOfTheBeholder

Path: `EyeOfTheBeholder/EyeOfTheBeholder.csproj`

`EyeOfTheBeholder` is an SDK-style `net48` console project for extracting/working with Eye of the Beholder PAK data. Several `.PAK` files are embedded resources.

Technical areas:

- `PakExtractor.cs`
- `FileExtractor.cs`
- Embedded `DataPak` resources.

Strong points:

- Self-contained asset extraction experiment.
- Embedded resources make it easy to run without external asset lookup.

Improvement points:

- Document extracted file formats and output destinations.
- Keep game-specific extraction separate from generic engine code.
- Add checksums or known-file validation for embedded resources.

## DungeonHackEditor

Path: `DungeonHackEditor/DungeonHackEditor.csproj`

`DungeonHackEditor` is a Windows Forms editor/runtime experiment with `RenderForm` and controls. It is not currently listed in the main solution file, but exists in the workspace.

Strong points:

- Potentially useful older WinForms rendering/editor surface.

Improvement points:

- Decide whether it is obsolete, backup, or should be brought back into the solution.
- If obsolete, move under an archive folder to reduce discovery noise.

## ConwayGameOfLife

Path: `ConwayGameOfLife/ConwayGameOfLife.csproj`

A separate Conway/Game of Life project from `Conway`. It appears smaller and may be an earlier or alternate implementation.

Improvement points:

- Decide whether to keep both Conway projects.
- Merge lessons into one maintained simulation sample if appropriate.

## Removed Backups and External Copies

Removed from the repository (unreferenced by the solution or any project): `Backup/` (old Poly2Tri copy), `MigrationBackup/`, the `Report*.diagsession` profiler dumps, and committed `bin/`, `obj/`, `.vs/` and `packages/` contents (now git-ignored). `nuget.exe` is git-ignored; download it from nuget.org when needed.

Still present: `poly2tri-cs-master/SwfTest`, `ExampleData`, `Debug` (bundled third-party examples), `DungeonHackEditor` (not in the solution, SlimDX-based), `EyeOfTheBeholder2`, `Doom`, `FunAndGamesWithSharpDX`.

Improvement points:

- Decide whether `DungeonHackEditor`, `EyeOfTheBeholder2`, `Doom` and `FunAndGamesWithSharpDX` are obsolete.
- `Brick-0191.png` (~59 MB) is duplicated in `FunAndGamesWithSlimDX/Resources` and `Textures`; consider Git LFS or removing one copy.
- Add folder-level README notes for archive/vendor status.

## Cross-Cutting Strengths

- The solution is a rich playground for renderer, editor, procedural generation, and classic game data experiments.
- Several applications exercise the engine from different angles: generated mazes, ray casting, cellular automata, map editing, and asset extraction.
- The shared engine now has stronger resource lifetime behavior and a clearer Direct3D performance path.
- The project contains enough real assets and formats to reveal practical rendering bugs that synthetic demos often miss.

## Cross-Cutting Improvement Plan

1. Stabilize build boundaries.
   - Keep active projects in the main solution.
   - Archive or exclude stale backup/vendor examples.
   - Ensure Debug and Release build consistently with `dotnet build`.

2. Reduce rendering overhead.
   - Align deferred context count with actual render workers.
   - Batch static world geometry by texture/material/type.
   - Continue removing hot-path allocations.

3. Strengthen render-pass state management.
   - Add explicit begin/end pass methods in `Renderer`.
   - Restore render target, depth state, topology, shaders, samplers, blend, rasterizer, and viewport after special passes.

4. Improve editor workflows.
   - Define whether `MazeEditor`, `MapEditor`, or `WorldEditor` is the primary editor path.
   - Keep procedural generation, authored map editing, and world composition responsibilities clear.

5. Add focused tests.
   - Geometry generation and UV tiling tests.
   - Collision bounding-box tests for batched walls.
   - WAD/PAK/map parsing tests.
   - Resource path and startup smoke tests.

6. Document assets and runtime assumptions.
   - Required texture folders.
   - Embedded versus file-system assets.
   - Working-directory expectations.
   - Keyboard/mouse controls for runnable demos.

## Recent Validation Snapshot

During the latest Direct3D improvement pass:

```text
MazeEditor Debug build: succeeded with 22 existing warnings
MazeEditor Release build: succeeded with 22 existing warnings
MazeEditor Release startup: MainWindow opened
```

These validations primarily cover `MazeEditor` and the shared `DungeonHack` engine. Other projects should be built and smoke-tested individually before being considered equally healthy.
