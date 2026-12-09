using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Reports whether a GameObject input points at an object that still exists.
    /// </summary>
    [CozyNodeMenu("GameObject", "Is Valid", Tooltip = "True when Target is set and has not been destroyed.")]
    public sealed class IsValidNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to check.")]
        public GameObject Target;

        [Output("Is Valid")]
        public bool IsValid;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(IsValid))
                return null;

            // Unity's null check also catches destroyed objects.
            return context.GetInputValue<GameObject>(nameof(Target)) != null;
        }
    }
}
