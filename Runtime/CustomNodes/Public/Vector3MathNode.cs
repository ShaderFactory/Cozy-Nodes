using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Adds or subtracts two Vector3 values, as selected in Options.
    /// </summary>
    [CozyNodeMenu("Utilities/Vector3", "Vector3 Math", Tooltip = "Adds or subtracts two Vector3 values, as selected in Options.")]
    public sealed class Vector3MathNode : CozyVector3Node
    {
        [Option("Operation", Tooltip = "The calculation applied to A and B.")]
        public Vector3MathOperation Operation = Vector3MathOperation.Add;

        [Input]
        public Vector3 A;

        [Input]
        public Vector3 B;

        [Output]
        public Vector3 Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            Vector3 first = context.GetInputValue<Vector3>(nameof(A));
            Vector3 second = context.GetInputValue<Vector3>(nameof(B));
            return context.GetOptionValue<Vector3MathOperation>(nameof(Operation)) == Vector3MathOperation.Subtract
                ? first - second
                : first + second;
        }
    }
}
