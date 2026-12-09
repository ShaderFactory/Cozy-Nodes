using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Moves a Transform to a position, then continues.
    /// </summary>
    [CozyNodeMenu("Transform", "Set Position", Tooltip = "Moves Target to Position, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetPositionNode : CozyTransformNode
    {
        [Option("Space", Tooltip = "World uses scene coordinates; Local is relative to the parent.")]
        public TransformSpace Space = TransformSpace.World;

        [Input("Target", Tooltip = "The Transform to move.")]
        public Transform Target;

        [Input("Position", Tooltip = "The new position.")]
        public Vector3 Position;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Position needs a Target Transform.");

            Vector3 value = context.GetInputValue<Vector3>(nameof(Position));
            if (context.GetOptionValue<TransformSpace>(nameof(Space)) == TransformSpace.Local)
                target.localPosition = value;
            else
                target.position = value;

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
