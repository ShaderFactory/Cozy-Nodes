using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Builds a Vector3 from three floats.
    /// </summary>
    [CozyNodeMenu("Utilities/Vector3", "Make Vector3", Tooltip = "Builds a Vector3 from X, Y and Z.")]
    public sealed class MakeVector3Node : CozyVector3Node
    {
        [Input]
        public float X;

        [Input]
        public float Y;

        [Input]
        public float Z;

        [Output("Vector3")]
        public Vector3 Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            return new Vector3(
                context.GetInputValue<float>(nameof(X)),
                context.GetInputValue<float>(nameof(Y)),
                context.GetInputValue<float>(nameof(Z)));
        }
    }
}
