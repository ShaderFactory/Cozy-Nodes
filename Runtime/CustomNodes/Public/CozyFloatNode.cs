namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Shared Float-value presentation. The turquoise accent mirrors Float
    /// ports, so calculations can be recognized at a glance.
    /// </summary>
    // The header is a darker shade of the accent so the title stays readable.
    [CozyNodeColor(0.150f, 0.480f, 0.431f)]
    [CozyNodeAccentColor(0.2745098f, 0.8784314f, 0.7882353f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    public abstract class CozyFloatNode : CozyNode
    {
    }
}
