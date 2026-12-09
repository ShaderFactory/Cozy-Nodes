namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Turns a GameObject on or off, then continues.
    /// </summary>
    [CozyNodeMenu("GameObject", "Set Active", Tooltip = "Turns Target on or off, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetActiveNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to turn on or off.")]
        public UnityEngine.GameObject Target;

        [Input("Active", Tooltip = "On when ticked, off when not.")]
        public bool Active = true;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            UnityEngine.GameObject target = context.GetInputValue<UnityEngine.GameObject>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Active needs a Target GameObject.");

            target.SetActive(context.GetInputValue<bool>(nameof(Active)));
            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
