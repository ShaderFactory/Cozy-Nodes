using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the X, Y and Z floats of a Vector3.
    /// </summary>
    [CozyNodeMenu("Utilities/Vector3", "Split Vector3", Tooltip = "Gives the X, Y and Z of a Vector3.")]
    public sealed class SplitVector3Node : CozyVector3Node
    {
        [Input("Vector3")]
        public Vector3 Value;

        [Output]
        public float X;

        [Output]
        public float Y;

        [Output]
        public float Z;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            Vector3 value = context.GetInputValue<Vector3>(nameof(Value));
            switch (outputPortName)
            {
                case nameof(X):
                    return value.x;
                case nameof(Y):
                    return value.y;
                case nameof(Z):
                    return value.z;
                default:
                    return null;
            }
        }
    }
}
