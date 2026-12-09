using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the number of direct children of a Transform.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Child Count", Tooltip = "How many direct children Target has.")]
    public sealed class GetChildCountNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform whose children to count.")]
        public Transform Target;

        [Output("Count")]
        public int Count;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Count))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            return target != null ? target.childCount : 0;
        }
    }
}
