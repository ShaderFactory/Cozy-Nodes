using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Makes a Transform the child of another, or moves it to the top of the
    /// hierarchy when Parent is empty, then continues.
    /// </summary>
    [CozyNodeMenu("Transform", "Set Parent", Tooltip = "Makes Target a child of Parent, then continues. An empty Parent moves Target to the top of the hierarchy.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetParentNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform to move in the hierarchy.")]
        public Transform Target;

        [Input("Parent", Tooltip = "The new parent. Leave empty to unparent.")]
        public Transform Parent;

        [Input("Keep World Position", Tooltip = "When ticked, Target stays where it is in the scene.")]
        public bool KeepWorldPosition = true;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Parent needs a Target Transform.");

            target.SetParent(
                context.GetInputValue<Transform>(nameof(Parent)),
                context.GetInputValue<bool>(nameof(KeepWorldPosition)));
            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
