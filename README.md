<p align="center">
  <img src="https://quietfalls.net/wp-content/uploads/2026/01/CozyNodes_Banner2.jpg" alt="Cozy Nodes" />
</p>

<h3 align="center">Build gameplay systems with friendly node graphs in Unity.</h3>

<p align="center">
  <a href="https://github.com/ShaderFactory/Cozy-Nodes/releases/latest"><img src="https://img.shields.io/github/v/release/ShaderFactory/Cozy-Nodes?label=release&color=orange" alt="Latest release" /></a>
  <img src="https://img.shields.io/badge/Unity-6000.6.1f1%2B-black?logo=unity" alt="Unity 6000.6.1f1 or later" />
  <img src="https://img.shields.io/badge/built%20on-Graph%20Toolkit-6c5ce7" alt="Built on Graph Toolkit" />
</p>

---

Cozy Nodes turns Unity's Graph Toolkit into a cozy place to build the parts of
a game that are easier to *see* than to read: dialogue, cutscenes, quests, UI
flow, game-state flow, or whatever your game needs.

You wire up nodes, press Play, and watch execution travel along the wires.
When the built-in nodes aren't enough, you write your own in plain C#, with
no editor code at all.

## ✨ What you get

- 🎬 **Watch your graph run.** In Play Mode, flow wires animate as execution
  moves through them, and nodes that are waiting keep glowing until they're done.
- 🧩 **Your own nodes in plain C#.** Inherit from `CozyNode`, add a few
  attributes, and it shows up in the graph. Cozy Nodes generates the editor side
  for you.
- 🎮 **Talk to your scene.** GameObject, Transform and Vector3 nodes, plus a
  **Self** node for the object running the graph.
- 🎛️ **Variables in the Inspector.** Point a graph at scene objects, or give each
  Graph Manager its own values, and see live values while the game runs.
- 🔀 **Real control flow.** Events, If/Else, loops, waits, nested graphs, and
  branches that can join back together.
- 🧱 **Contexts and blocks.** Ordered containers for step-by-step logic, like
  a list of actions in a cutscene.
- 🏃 **Runs anywhere.** Use the Graph Manager component, or run a graph straight
  from code with no GameObject at all.

## ⚙️ Requirements

- **Unity 6.6.1f1 (6000.6.1f1) or later.**
- Graph Toolkit already ships inside the Editor. Don't install the old
  experimental Graph Toolkit package.

## 💻 Installation

1. In Unity, open **Window > Package Management > Package Manager**.
2. Click **+ > Install package from git URL...**.
3. Paste `https://github.com/ShaderFactory/Cozy-Nodes.git`
   (or add `#v2.4.0` to pin a version).
4. Click **Install**.

## 🚀 Your first graph in a minute

1. **Assets > Create > Cozy Tools > Cozy Graph.**
2. Open it. It already starts with **On Graph Start → Print**.
3. Type a message into **Print**.
4. On any GameObject, **Add Component > Cozy Nodes > Graph Manager** and drop
   your graph into **Runtime Graph**.
5. Press **Play** and check the Console. 🎉

## 🛠️ Make your own node

A node is just a C# class. This one spins whatever you plug into it:

```csharp
using ShaderFactory.CozyNodes.Runtime;

[CozyNodeMenu("My Game", "Spin", Tooltip = "Turns Target a little, then continues.")]
[FlowInput]
[FlowOutput]
public sealed class SpinNode : CozyNode
{
    [Input("Target")] public UnityEngine.Transform Target;
    [Input("Degrees")] public float Degrees = 15f;

    public override CozyNodeExecutionResult Execute(CozyNodeContext context)
    {
        var target = context.GetInputValue<UnityEngine.Transform>(nameof(Target));
        if (target == null)
            return CozyNodeExecutionResult.Fail("Spin needs a Target.");

        target.Rotate(0f, context.GetInputValue<float>(nameof(Degrees)), 0f);
        return CozyNodeExecutionResult.ContinueWith("out");
    }
}
```

Save the script, and **My Game > Spin** shows up in the graph's node menu.
Colors, icons, options, value nodes, contexts and blocks are all covered in
the manual.

## 📦 Built-in nodes

| Category | Nodes |
| --- | --- |
| **Events** | On Graph Start, On Update, On Late Update, On Event, Emit Event, Wait For Event |
| **Control Flow** | If/Else, If Then Continue, For Loop, Wait For Seconds, Stop Graph |
| **GameObject** | Self, Set Active, Is Active, Is Valid, Get/Set Name, Get/Set Tag, Compare Tag, Get/Set Layer, Find By Name, Find By Tag, Instantiate, Destroy, Get Transform |
| **Transform** | Get/Set Position, Get/Set Rotation, Get/Set Scale, Translate, Rotate, Look At, Get Direction, Get/Set Parent, Get Child Count, Get Child, Find Child, Get GameObject |
| **Scene Management** | Load Scene, Load Scene And Wait, Reload Active Scene, Set Active Scene, Is Scene Loaded, Get Active Scene Info |
| **Math & Comparison** | Float Math, Integer Math, Compare Numbers, Compare Strings, Compare Boolean |
| **Vector3** | Make, Split, Vector3 Math, Scale, Distance |
| **String** | Combine, Format, Contains, Starts/Ends With, Replace, Substring, Trim, To Upper/Lower, Length, Is Empty |
| **Array** | Array Make, Array Empty, Array Get Item, Array Length |
| **Other** | Set Variable, Print, Quit Application |

## 📚 Learn more

- 📖 **[Manual](Documentation~/Manual.md)**: everything in depth, from custom
  nodes, contexts and blocks to nested graphs and running without a GameObject,
  plus details on every built-in node.
- 📝 **[Changelog](CHANGELOG.md)**: what changed in each version.
- 🏷️ **[Releases](https://github.com/ShaderFactory/Cozy-Nodes/releases)**:
  release notes and versions you can pin.

> [!WARNING]
> Cozy Nodes is under active development. It's growing fast, and small details
> of the API may still change between versions.

<p align="center"><sub>Made with ☕ by <a href="https://www.shaderfactory.com">Shader Factory</a>.</sub></p>
