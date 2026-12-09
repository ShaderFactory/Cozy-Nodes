using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Finds a child of a Transform by name. Inactive children are found too.
    /// </summary>
    [CozyNodeMenu("Transform", "Find Child", Tooltip = "The direct child of Target called Name, or nothing. A path such as Arm/Hand reaches deeper.")]
    public sealed class FindChildNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform to search under.")]
        public Transform Target;

        [Input("Name", Tooltip = "The child's name, or a path such as Arm/Hand.")]
        public string Name;

        [Output("Child")]
        public Transform Child;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Child))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            string name = context.GetInputValue<string>(nameof(Name));
            if (target == null || string.IsNullOrEmpty(name))
                return null;

            return target.Find(name);
        }
    }
}
