namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Shared presentation base for nodes that move, turn, scale or parent a
    /// Transform.
    /// </summary>
    // Green, after the Transform type colour (#B2FF59). The header is a darker
    // shade of it so the white icon and title stay readable.
    [CozyNodeColor(0.335f, 0.48f, 0.168f)]
    [CozyNodeAccentColor(0.698f, 1f, 0.349f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    [CozyNodeIcon("Packages/com.shaderfactory.cozynodes/Editor/Icons/Transform.png")]
    public abstract class CozyTransformNode : CozyNode
    {
    }
}
