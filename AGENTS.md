# Cozy Nodes — Development Style

## Goal

Cozy Nodes is a reusable node-graph framework for Unity games. It must stay
independent from any one game while making custom game nodes straightforward to add.

## Code style

- Prefer explicit, readable C# over condensed syntax.
- Use descriptive variable names and keep each method focused on one job.
- Comment the intent and the flow of non-obvious code, especially graph import,
  runtime evaluation, serialization, and execution decisions.
- Follow the existing project's direct, explanatory commenting style.
- Keep abstractions small. Do not add complexity before a concrete graph feature needs it.

## Architecture

- Keep editor-only Graph Toolkit code separate from runtime code.
- Keep core behavior generic. Do not add importer or executor special cases for a
  particular game node when a shared node contract can express the behavior.
- Separate flow nodes from value nodes:
  - Flow nodes use execution ports to perform actions and choose the next path.
  - Value nodes are evaluated only when another node asks for their output.
- Runtime value evaluation must follow input connections recursively until it reaches
  a direct value or a source node that can calculate the requested output.

## Versioning

- Every change set bumps `version` in `package.json` (Semantic Versioning) and adds
  an entry to `CHANGELOG.md`. Removing or renaming a public node, attribute or
  type is a major version.
- Releases are GitHub Releases tagged `vX.Y.Z`, with the changelog entry as notes.

## Verification

- When adding a core node, build the smallest graph that proves its behavior.
- Check Unity Console output after the graph is imported and after entering Play mode.

## Working context

- This is a standalone Unity package, not a Quiet Falls-specific system. Keep it
  reusable and do not modify the game project just to develop the package unless
  the user asks for integration.
- Use the documented public Graph Toolkit extension points; do not modify or fork
  Graph Toolkit. The package requires Unity 6000.6.1f1 or later.
- Prefer authoring core nodes through the same public `CozyNode` API available to
  package users. The generated editor adapters are part of that existing bridge;
  avoid adding node-specific workarounds or unnecessary adapter layers.
- `README.md` documents installation, public usage, nodes and generated files.
  `CHANGELOG.md` records version history. Check the current code and Git status
  before relying on older conversation notes.
- `Assets/CozyNodes.Generated` belongs to the consuming Unity project and is
  regenerated. Do not edit generated files by hand. Adapter generation lives in
  `Editor/Generation`, graph import in `Editor/Graph`, and node/runtime code in
  `Runtime/CustomNodes` and `Runtime`.

## Handoff: 2.3.0

- Version 2.3.0 was committed as `de0422f` and pushed to `main`. No GitHub
  release or tag was created as part of that push. Verify current Git state
  before making further assumptions.
- The update adds Quit Application and changes generated adapter handling:
  generated files are ignored by Git, and graphs depend on an adapter hash so
  they can be reimported when adapters change. See the changelog and code for
  details.
- These changes have not yet been verified in Unity in this handoff. Test Quit
  Application in Play Mode and a build, and check graph imports and Console
  output after adapter generation in a fresh project. Do not present these tests
  as passed until they have actually run.
- The user prefers simple, readable code, clear comments, candid explanations,
  and no extra complexity just to make a feature work. Explain material design
  tradeoffs before introducing a broader abstraction.
