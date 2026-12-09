# Cozy Nodes — development context and handoff

This document preserves decisions and ideas from the project's conversations for
future collaborators and coding agents. It is a snapshot from 2026-12-08, not a
specification that overrides current code or the user's latest instructions.
Inspect the repository, Git status, README and changelog before making changes.

## Vision

Cozy Nodes is a reusable Unity graph framework for coordinating gameplay, not a
dialogue system tied to one game. Intended uses include dialogue, cutscenes,
quests, UI, scene transitions, game startup and smaller independent subsystems.
The graph can orchestrate game-specific behavior; the package must not depend on
Quiet Falls classes, a particular inventory, quest model or save format.

Game developers should be able to write their own nodes in C# without writing a
separate Graph Toolkit editor class. The user likes the approachability of xNode:
a node class with attributes declaring inputs, outputs and presentation. This is
an inspiration for the authoring experience, not a claim that Cozy Nodes and
xNode have identical internals or support every possible feature.

## How the user likes to work

- Be candid, especially when an assumption is uncertain or an idea requires a
  larger change. The user explicitly wants disagreement when appropriate, not
  automatic agreement or unsupported assurances that a solution is clean.
- Favor straightforward, readable C#, descriptive names and helpful comments
  about intent and non-obvious behavior. Split responsibilities when a class grows.
- Avoid unnecessary layers, special cases and speculative abstractions. Explain
  meaningful tradeoffs before a broader architectural change.
- Keep the README welcoming to package users: the user prefers node descriptions
  and images over internal development principles or a long technical runtime
  explanation. Internal guidance belongs in developer documentation.
- Use official Graph Toolkit extension points and preserve its native workflow;
  do not fork or modify the Toolkit. In particular, custom nodes should appear
  in the normal right-click node menu, not depend on an invented toolbar menu.
- Explain clearly what was changed and what was actually tested. Ask for Unity
  Console output when needed; do not imply that the Console is visible live.

## Architecture and decisions

- Separate editor-only graph authoring/import from the runtime. Runtime graphs
  are imported data; a running session owns mutable state. The Blackboard is the
  authoring source for variable definitions, not a separate competing variable
  system. Runtime writes should not modify the graph asset.
- Nodes can be actions with execution flow or values evaluated on demand.
  Multiple named flow outputs enable conditional paths. One value output may
  feed multiple inputs; that sharing alone is not a circular dependency.
- A disconnected execution output can end a path naturally. An End node should
  not be mandatory and normal completion should not spam the Console. Actual
  broken references and invalid states should still be reported.
- Keep event/trigger communication generic. Game code can signal a graph, and a
  graph can notify game code; game-specific nodes can integrate both sides. The
  README describes the current distinction among Wait For Event, On Event,
  targeted triggers, global events and outgoing Emit Event. These names evolved:
  do not treat old chat terminology as the current API.
- Support useful type conversions deliberately and validate incompatible
  connections in the editor. The user wants simple connections where reasonable,
  not scattered node-specific conversion hacks. Consult the current converter and
  editor validation before changing supported conversions.
- Keep node menus and presentation legible: sensible categories, spaced titles,
  long text fields when appropriate, and optional widths, colors and icons through
  supported customization. Appearance should not change runtime semantics.
- Do not hide infrastructure or base classes as if they were user-facing nodes.
  The right-click menu previously exposed `CozyEditorNode` and `CustomCozyNode`;
  graph auto-inclusion and adapter discovery deserve care when changing it.

## State checked in this handoff

- Package version is 2.3.0; the README specifies Unity 6000.6.1f1 or later.
  Unity 6000.3 was previously tried and produced missing Graph Toolkit errors.
- `PrintNode` and `StringCombineNode` currently use the public CozyNode-based
  authoring mechanism. Earlier discussion saying the Print node still needed to
  be migrated is historical. Generated adapters and reflection are existing
  shared infrastructure; they are not inherently a problem. A proposed extra
  configured adapter for starter nodes was rejected as unnecessary complexity.
- The README documents supported scalar values, arrays, enum **options**,
  contexts and blocks, type parameters, subgraphs, sessions and scene nodes.
  Do not assume enum options imply arbitrary enum-valued ports are supported.
- The README describes new graphs starting with On Graph Start and Print.
  `CozyGraph` currently creates them using generated adapters after graph
  creation. The user wants creation directly in the Project browser, not an
  Explorer save dialog. Graph-specific initial print text was explicitly dropped
  as unnecessary complexity.
- The user tested earlier versions of Branch/boolean flow, variable writes,
  triggers, and a custom Repeat Text node. Those historical successes are not
  proof that the current 2.3.0 package was fully regression-tested.
- The 2.3.0 changes add Quit Application and change generated-adapter handling
  and graph reimport. In this handoff they were committed and pushed, but not
  tested in Unity. Test Quit Application in Play Mode and in a build; also test
  fresh-clone adapter generation, graph reimport, Console output and graph
  execution. The user chose not to run those tests in this conversation.
- An earlier namespace rename caused missing-type warnings after recompilation.
  It was suggested that restarting Unity might clear stale editor state, but no
  resolution was verified here. Diagnose any recurrence from actual serialized
  assets and logs rather than assuming it is just a cache or adding a workaround.

## Documentation discrepancies to investigate

These observations need verification, not automatic changes:

- The README says Print supports Log, Warning, Error, Assert and Exception, while
  the current `CozyLogType` enum lists Log, Warning and Error.
- The README's scene section describes Load Scene And Wait, but later says the
  first set does not include asynchronous loading. That later statement appears
  stale and should be reconciled with the implementation.
- An earlier goal was a multiline Print message. The current Print source has a
  width attribute but no `CozyTextArea` on Message; verify the actual editor UI
  and intended behavior before calling this a regression or changing it.

## Ideas, not commitments

- Save-data integration, more floating-point utilities and signals or events
  carrying values were discussed. They are not a locked roadmap: review current
  support, decide ownership and semantics, and discuss meaningful tradeoffs first.
- The user considered a String Combine separator option such as none, space or
  newline. Treat it as a possible usability feature, not a required next task.
- A game could provide a custom node that reads session/player information or
  grants a reward. Cozy Nodes should provide generic extension and communication
  mechanisms, rather than becoming aware of that game's save or currency.
- The README's planned save-data nodes should not automatically mean binding the
  core to a specific save system. Clarify the desired generic contract first.

## Where to look

- `AGENTS.md`: working agreement and concise handoff instructions.
- `README.md`: public usage, node examples and generated-file behavior.
- `CHANGELOG.md`: version-by-version history and breaking changes.
- `Runtime/CustomNodes/Public`: built-in nodes using the public authoring API.
- `Runtime/CustomNodes`, `Runtime/MonoBehaviours` and `Runtime`: node API,
  runtime representation and graph hosting/execution.
- `Editor/Generation`, `Editor/Nodes` and `Editor/Graph`: adapters, editor node
  presentation, graph authoring, validation and importing.
- Generated content in a consuming project's `Assets/CozyNodes.Generated` is
  rebuilt automatically. Do not edit it as source code.
