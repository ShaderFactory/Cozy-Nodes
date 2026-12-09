using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Renames a GameObject, then continues.
    /// </summary>
    [CozyNodeMenu("GameObject", "Set Name", Tooltip = "Renames Target, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetNameNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to rename.")]
        public GameObject Target;

        [Input("Name", Tooltip = "The new name.")]
        public string Name;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Name needs a Target GameObject.");

            target.name = context.GetInputValue<string>(nameof(Name)) ?? string.Empty;
            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
