using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the tag of a GameObject, or an empty string without one.
    /// </summary>
    [CozyNodeMenu("GameObject", "Get Tag", Tooltip = "The tag of Target.")]
    public sealed class GetTagNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject whose tag to read.")]
        public GameObject Target;

        [Output("Tag")]
        public string Tag;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Tag))
                return null;

            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            return target != null ? target.tag : string.Empty;
        }
    }
}
