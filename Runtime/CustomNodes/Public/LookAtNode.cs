using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Turns a Transform so its forward axis points at another Transform, then
    /// continues.
    /// </summary>
    [CozyNodeMenu("Transform", "Look At", Tooltip = "Turns Target so it faces Look Target, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class LookAtNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform to turn.")]
        public Transform Target;

        [Input("Look Target", Tooltip = "The Transform to face.")]
        public Transform LookTarget;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            Transform lookTarget = context.GetInputValue<Transform>(nameof(LookTarget));
            if (target == null || lookTarget == null)
                return CozyNodeExecutionResult.Fail("Look At needs both a Target and a Look Target.");

            target.LookAt(lookTarget);
            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
