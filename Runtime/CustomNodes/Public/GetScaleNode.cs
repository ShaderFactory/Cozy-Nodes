using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the local scale of a Transform.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Scale", Tooltip = "The local scale of Target.")]
    public sealed class GetScaleNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform to read.")]
        public Transform Target;

        [Output("Scale")]
        public Vector3 Scale;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Scale))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return Vector3.zero;

            return target.localScale;
        }
    }
}
