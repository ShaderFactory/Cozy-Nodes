using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Multiplies a Vector3 by a float.
    /// </summary>
    [CozyNodeMenu("Utilities/Vector3", "Scale Vector3", Tooltip = "Multiplies Vector3 by Factor.")]
    public sealed class ScaleVector3Node : CozyVector3Node
    {
        [Input("Vector3")]
        public Vector3 Value;

        [Input("Factor")]
        public float Factor = 1f;

        [Output]
        public Vector3 Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            return context.GetInputValue<Vector3>(nameof(Value)) * context.GetInputValue<float>(nameof(Factor));
        }
    }
}
