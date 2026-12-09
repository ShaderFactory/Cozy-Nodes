using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Reports whether a GameObject has a given tag.
    /// </summary>
    [CozyNodeMenu("GameObject", "Compare Tag", Tooltip = "True when Target has Tag.")]
    public sealed class CompareTagNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to check.")]
        public GameObject Target;

        [Input("Tag", Tooltip = "The tag to look for.")]
        public string Tag = "Untagged";

        [Output("Has Tag")]
        public bool HasTag;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(HasTag))
                return null;

            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            if (target == null)
                return false;

            // Plain comparison rather than CompareTag, so an undefined tag gives
            // false instead of an error.
            return target.tag == context.GetInputValue<string>(nameof(Tag));
        }
    }
}
