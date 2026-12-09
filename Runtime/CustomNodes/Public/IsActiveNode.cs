using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Reports whether a GameObject is switched on, by itself and in the scene.
    /// </summary>
    [CozyNodeMenu("GameObject", "Is Active", Tooltip = "Whether Target is on. Active In Hierarchy is false when a parent is off.")]
    public sealed class IsActiveNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to check.")]
        public GameObject Target;

        [Output("Active Self", Tooltip = "Target's own on/off switch.")]
        public bool ActiveSelf;

        [Output("Active In Hierarchy", Tooltip = "True only when Target and all its parents are on.")]
        public bool ActiveInHierarchy;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            if (target == null)
                return false;

            switch (outputPortName)
            {
                case nameof(ActiveSelf):
                    return target.activeSelf;
                case nameof(ActiveInHierarchy):
                    return target.activeInHierarchy;
                default:
                    return null;
            }
        }
    }
}
