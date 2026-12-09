using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the distance between two points.
    /// </summary>
    [CozyNodeMenu("Utilities/Vector3", "Distance", Tooltip = "The distance between points A and B.")]
    public sealed class Vector3DistanceNode : CozyVector3Node
    {
        [Input]
        public Vector3 A;

        [Input]
        public Vector3 B;

        [Output]
        public float Distance;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Distance))
                return null;

            return Vector3.Distance(
                context.GetInputValue<Vector3>(nameof(A)),
                context.GetInputValue<Vector3>(nameof(B)));
        }
    }
}
