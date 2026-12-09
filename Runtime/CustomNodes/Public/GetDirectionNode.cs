using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the world-space forward, right or up direction of a Transform.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Direction", Tooltip = "The world direction Target's forward, right or up axis points in, as chosen in Options.")]
    public sealed class GetDirectionNode : CozyTransformNode
    {
        [Option("Direction", Tooltip = "Which of Target's axes to give.")]
        public TransformDirection Direction = TransformDirection.Forward;

        [Input("Target", Tooltip = "The Transform to read.")]
        public Transform Target;

        [Output("Direction")]
        public Vector3 Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return Vector3.zero;

            switch (context.GetOptionValue<TransformDirection>(nameof(Direction)))
            {
                case TransformDirection.Right:
                    return target.right;
                case TransformDirection.Up:
                    return target.up;
                default:
                    return target.forward;
            }
        }
    }
}
