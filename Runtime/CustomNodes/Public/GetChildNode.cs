using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives one direct child of a Transform by its position in the hierarchy.
    /// </summary>
    [CozyNodeMenu("Transform", "Get Child", Tooltip = "The child of Target at Index (0 is the first), or nothing when Index is out of range.")]
    public sealed class GetChildNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform whose child to read.")]
        public Transform Target;

        [Input("Index", Tooltip = "0 is the first child.")]
        public int Index;

        [Output("Child")]
        public Transform Child;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Child))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            int index = context.GetInputValue<int>(nameof(Index));
            if (target == null || index < 0 || index >= target.childCount)
                return null;

            return target.GetChild(index);
        }
    }
}
