namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Tests whether two boolean values match or differ. No ordering operations
    /// are exposed because booleans have no meaningful numeric order.
    /// </summary>
    [CozyNodeMenu("Utilities/Comparison", "Compare Boolean", Tooltip = "True when the two booleans are equal, or different, as selected in Options.")]
    // Purple header, after Boolean ports; the accent comes from the base.
    [CozyNodeColor(0.356f, 0.316f, 0.480f)]
    [CozyNodeHeaderTextColor(1f, 1f, 1f)]
    public sealed class CompareBooleanNode : CozyCompareNode<BooleanComparisonOperation>
    {
        [Input]
        public bool A;

        [Input]
        public bool B;

        [Output]
        public bool Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            bool firstValue = context.GetInputValue<bool>(nameof(A));
            bool secondValue = context.GetInputValue<bool>(nameof(B));
            BooleanComparisonOperation comparison =
                context.GetOptionValue<BooleanComparisonOperation>(nameof(Comparison));

            return comparison == BooleanComparisonOperation.Equal
                ? firstValue == secondValue
                : firstValue != secondValue;
        }
    }
}
