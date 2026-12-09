using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Moves a Transform by an offset, then continues. In Local space the offset follows its own axes.
    /// </summary>
    [CozyNodeMenu("Transform", "Translate", Tooltip = "Moves Target by Offset, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class TranslateNode : CozyTransformNode
    {
        [Option("Space", Tooltip = "World uses scene coordinates; Local is relative to the parent.")]
        public TransformSpace Space = TransformSpace.World;

        [Input("Target", Tooltip = "The Transform to move.")]
        public Transform Target;

        [Input("Offset", Tooltip = "How far to move.")]
        public Vector3 Offset;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            Transform target = context.GetInputValue<Transform>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Translate needs a Target Transform.");

            Vector3 value = context.GetInputValue<Vector3>(nameof(Offset));
            if (context.GetOptionValue<TransformSpace>(nameof(Space)) == TransformSpace.Local)
                target.Translate(value, UnityEngine.Space.Self);
            else
                target.Translate(value, UnityEngine.Space.World);

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
