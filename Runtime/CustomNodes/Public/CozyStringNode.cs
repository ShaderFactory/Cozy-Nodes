namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Shared presentation for the built-in String node family. Concrete nodes
    /// still declare their own menu title and behavior, while this base keeps
    /// their visual language consistent.
    /// </summary>
    // Orange, after String ports: a darker shade in the header keeps the
    // white icon and title readable. Nodes without their own icon use
    // Editor/Icons/String.png.
    [CozyNodeColor(0.480f, 0.273f, 0.028f)]
    [CozyNodeIcon("Packages/com.shaderfactory.cozynodes/Editor/Icons/String.png")]
    [CozyNodeAccentColor(0.7372549f, 0.4196078f, 0.0431373f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    public abstract class CozyStringNode : CozyNode
    {
    }
}
