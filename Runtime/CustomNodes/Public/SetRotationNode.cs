using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Sets the rotation of a Transform from Euler angles in degrees, then continues.
    /// </summary>
    [CozyNodeMenu("Transform", "Set Rotation", Tooltip = "Turns Target to face Rotation (Euler angles in degrees), then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetRotationNode : CozyTransformNode
    {
        [Option("Space", Tooltip = "World uses scene coordinates; Local is relative to the parent.")]
        public TransformSpace Space = TransformSpace.World;

        [Input("Target", Tooltip = "The Transform to turn.")]
        public Transform Target;

        [Input("Rotation", Tooltip = "The new rotation as Euler angles in degrees.")]
        public Vector3 Rotation;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Rotation needs a Target Transform.");

            Vector3 value = context.GetInputValue<Vector3>(nameof(Rotation));
            if (context.GetOptionValue<TransformSpace>(nameof(Space)) == TransformSpace.Local)
                target.localEulerAngles = value;
            else
                target.eulerAngles = value;

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
