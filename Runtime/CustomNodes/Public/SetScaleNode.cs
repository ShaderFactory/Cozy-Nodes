using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Sets the local scale of a Transform, then continues.
    /// </summary>
    [CozyNodeMenu("Transform", "Set Scale", Tooltip = "Sets the local scale of Target, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetScaleNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform to scale.")]
        public Transform Target;

        [Input("Scale", Tooltip = "The new local scale. 1, 1, 1 is the original size.")]
        public Vector3 Scale = Vector3.one;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Scale needs a Target Transform.");

            Vector3 value = context.GetInputValue<Vector3>(nameof(Scale));
            target.localScale = value;

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
