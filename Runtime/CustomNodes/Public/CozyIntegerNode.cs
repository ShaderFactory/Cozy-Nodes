namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Shared Integer-value presentation. The blue accent mirrors Integer
    /// ports, so calculations can be recognized at a glance.
    /// </summary>
    // The header is a darker shade of the accent so the title stays readable.
    [CozyNodeColor(0.143f, 0.292f, 0.480f)]
    [CozyNodeAccentColor(0.2980392f, 0.6078431f, 1f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    public abstract class CozyIntegerNode : CozyNode
    {
    }
}
