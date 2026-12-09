namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Shared Vector3-value presentation. The yellow accent follows Unity's own
    /// colour for vectors.
    /// </summary>
    // The header is a darker shade of the accent so the white icon and
    // title stay readable.
    [CozyNodeColor(0.480f, 0.419f, 0.151f)]
    [CozyNodeAccentColor(0.957f, 0.835f, 0.302f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    [CozyNodeIcon("Packages/com.shaderfactory.cozynodes/Editor/Icons/Vector3.png")]
    public abstract class CozyVector3Node : CozyNode
    {
    }
}
