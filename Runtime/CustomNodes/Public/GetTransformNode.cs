namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the Transform of a GameObject, or nothing when there is no
    /// GameObject.
    /// </summary>
    [CozyNodeMenu("GameObject", "Get Transform", Tooltip = "The Transform of Target.")]
    public sealed class GetTransformNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject whose Transform to read.")]
        public UnityEngine.GameObject Target;

        [Output("Transform")]
        public UnityEngine.Transform Transform;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Transform))
                return null;

            UnityEngine.GameObject target = context.GetInputValue<UnityEngine.GameObject>(nameof(Target));
            return target != null ? target.transform : null;
        }
    }
}
