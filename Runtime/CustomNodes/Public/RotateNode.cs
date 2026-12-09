using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Turns a Transform by Euler angles in degrees, then continues. In Local space it turns around its own axes.
    /// </summary>
    [CozyNodeMenu("Transform", "Rotate", Tooltip = "Turns Target by Euler Angles (degrees), then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class RotateNode : CozyTransformNode
    {
        [Option("Space", Tooltip = "World uses scene coordinates; Local is relative to the parent.")]
        public TransformSpace Space = TransformSpace.World;

        [Input("Target", Tooltip = "The Transform to turn.")]
        public Transform Target;

        [Input("Euler Angles", Tooltip = "How far to turn around each axis, in degrees.")]
        public Vector3 EulerAngles;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Rotate needs a Target Transform.");

            Vector3 value = context.GetInputValue<Vector3>(nameof(EulerAngles));
            if (context.GetOptionValue<TransformSpace>(nameof(Space)) == TransformSpace.Local)
                target.Rotate(value, UnityEngine.Space.Self);
            else
                target.Rotate(value, UnityEngine.Space.World);

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
