using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the parent of a Transform, or nothing at the top of the hierarchy.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Parent", Tooltip = "The parent of Target, or nothing when it has none.")]
    public sealed class GetParentNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform whose parent to read.")]
        public Transform Target;

        [Output("Parent")]
        public Transform Parent;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Parent))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            return target != null ? target.parent : null;
        }
    }
}
