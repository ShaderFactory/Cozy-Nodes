# Changelog

All notable changes to Cozy Nodes are documented here. The package follows
[Semantic Versioning](https://semver.org): a major version for breaking changes,
a minor version for new features, a patch version for fixes.

## [2.4.0] - 2026-12-08

### Added
- While a graph runs in Play Mode with its window open, each flow wire now
  animates as execution travels along it, alongside the existing node pulse.
  Graphs are reimported automatically to record the wire information.
- A node a flow is waiting on, such as Wait For Seconds, keeps animating until
  the wait ends.
- **GameObject**, **Transform** and **Vector3** variable and port types. A
  GameObject connects directly to a Transform input and vice versa.
- GameObject nodes: Set Active, Is Active, Is Valid, Get/Set Name, Get/Set
  Tag, Compare Tag, Get/Set Layer, Find By Name, Find By Tag, Instantiate,
  Destroy and Get Transform. They share a blue header and a GameObject icon.
- Transform nodes: Get/Set Position, Get/Set Rotation, Get/Set Scale,
  Translate, Rotate, Look At, Get Direction, Get/Set Parent, Get Child Count,
  Get Child, Find Child and Get GameObject. They share a green header, after
  the Transform type colour, and a Transform icon.
- Vector3 nodes (Utilities > Vector3): Make, Split, Vector3 Math, Scale and
  Distance. They share a gold header and an axes icon.
- The **Graph Manager** (`CozyManager`) Inspector lists the graph's Blackboard
  variables, and each can be given this manager's own value. This is how a
  graph is pointed at scene objects. In Play Mode it also shows live values.
- **Self** node (GameObject category): the GameObject and Transform the graph
  runs on, set through the new `CozyGraphSession.Owner`.
- Several flow wires can now connect to one flow input, so branches such as
  the two sides of an If/Else can rejoin at the same node.
- `CozyGraphSession.TryGetVariableID` finds a variable by name, for sessions
  run without a GameObject.

### Changed
- Node headers now use a darker shade of their type colour: String nodes are
  orange (with a shared String icon), Compare Boolean is purple, Float Math
  and Integer Math use the Float and Integer colours, and Print is red.

### Fixed
- The node pulse during Play Mode never appeared, because Cozy looked up a
  visualization context without ever creating one.

## [2.3.0] - 2026-11-12

### Added
- **Quit Application** (Application): closes the game; in the Editor it stops
  Play Mode.

## [2.2.0] - 2026-11-12

### Changed
- The generated folder (`Assets/CozyNodes.Generated`) is no longer meant to be
  versioned: Cozy Nodes writes a `.gitignore` inside it that ignores everything
  except itself. Projects that already committed it can remove it from Git with
  `git rm -r --cached Assets/CozyNodes.Generated/Editor Assets/CozyNodes.Generated/Editor.meta`.

### Fixed
- Graphs are reimported automatically once the generated adapters change,
  including the first generation in a fresh clone (previously graphs imported
  before the adapters existed stayed broken until reimported by hand).

## [2.1.0] - 2026-11-12

### Added
- **Load Scene And Wait** (Scene Management): loads a scene asynchronously and
  continues the flow once it has finished loading, for graphs that survive
  scene changes.
- **If Then Continue** (Control Flow): runs the True or False path, then
  continues through Then. Lets both cases of a condition reach the same next
  step, since a Graph Toolkit input accepts a single wire.

## [2.0.0] - 2026-11-12

### Breaking
- **Int Comparison** and **Float Comparison** were removed. Use **Compare Numbers**,
  which accepts integers and floats. Graphs that used the old nodes must be updated.
- Legacy nodes (Add Integer, Greater Than Integer, Invoke Event, End, Branch,
  Combine String) and the old samples were removed.
- Assemblies were renamed to `shaderfactory.cozynodes.runtime` and
  `shaderfactory.cozynodes.editor`.
- `CozyManager` moved to `Runtime/MonoBehaviours`, and graph execution now runs
  through sessions, scopes and execution flows (`CozyGraphSession`,
  `CozyGraphScope`, `CozyExecutionFlow`).

### Added
- Sub Graphs, including data outputs.
- Arrays of string, integer, float and boolean: Array Make, Array Empty,
  Array Get Item, Array Length.
- Context and Block nodes (`CozyContext`, `CozyBlock`).
- Scene Management nodes: Load Scene, Reload Active Scene, Set Active Scene,
  Get Active Scene Info, Is Scene Loaded.
- Events: On Update, On Late Update, Emit Event, plus the
  `CozyGraphEventListener` and `CozyGraphGlobalEventEmitter` components.
- Control flow: Wait For Seconds, Stop Graph; improved For Loop and Wait For Trigger.
- Comparison: Compare Numbers, Compare Strings, Compare Boolean.
- `[ProvidedInputSet]`: one input port per entry returned by an
  `ICozyInputSetProvider`, keyed by a stable key.
- Hover descriptions: `Tooltip` on `[CozyNodeMenu]`, `[CozyContextMenu]` and
  `[CozyBlockMenu]` is shown on the node header. Every built-in node has one.
- Node colors, widths and custom icons through attributes.

### Fixed
- Implicit conversion between port types.
- Value outputs exposed by Sub Graphs.

## [1.0.0]
- First usable release.
