using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the position of a Transform in world or local space.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Position", Tooltip = "The position of Target.")]
    public sealed class GetPositionNode : CozyTransformNode
    {
        [Option("Space", Tooltip = "World gives the value in the scene; Local gives it relative to the parent.")]
        public TransformSpace Space = TransformSpace.World;

        [Input("Target", Tooltip = "The Transform to read.")]
        public Transform Target;

        [Output("Position")]
        public Vector3 Position;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Position))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return Vector3.zero;

            TransformSpace space = context.GetOptionValue<TransformSpace>(nameof(Space));
            return space == TransformSpace.Local ? target.localPosition : target.position;
        }
    }
}
