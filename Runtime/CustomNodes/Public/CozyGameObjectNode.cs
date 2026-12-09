namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Shared presentation base for nodes that work with scene GameObjects.
    /// </summary>
    // Blue, after Unity's GameObject cube; green belongs to Transform.
    [CozyNodeColor(0.157f, 0.243f, 0.345f)]
    [CozyNodeAccentColor(0.400f, 0.659f, 0.933f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    [CozyNodeIcon("Packages/com.shaderfactory.cozynodes/Editor/Icons/GameObject.png")]
    public abstract class CozyGameObjectNode : CozyNode
    {
    }
}
