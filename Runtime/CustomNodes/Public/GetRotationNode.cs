using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the rotation of a Transform as Euler angles in degrees.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Rotation", Tooltip = "The rotation of Target as Euler angles in degrees.")]
    public sealed class GetRotationNode : CozyTransformNode
    {
        [Option("Space", Tooltip = "World gives the value in the scene; Local gives it relative to the parent.")]
        public TransformSpace Space = TransformSpace.World;

        [Input("Target", Tooltip = "The Transform to read.")]
        public Transform Target;

        [Output("Rotation")]
        public Vector3 Rotation;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Rotation))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return Vector3.zero;

            TransformSpace space = context.GetOptionValue<TransformSpace>(nameof(Space));
            return space == TransformSpace.Local ? target.localEulerAngles : target.eulerAngles;
        }
    }
}
