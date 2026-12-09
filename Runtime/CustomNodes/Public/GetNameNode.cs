using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the name of a GameObject, or an empty string without one.
    /// </summary>
    [CozyNodeMenu("GameObject", "Get Name", Tooltip = "The name of Target.")]
    public sealed class GetNameNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject whose name to read.")]
        public GameObject Target;

        [Output("Name")]
        public string Name;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Name))
                return null;

            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            return target != null ? target.name : string.Empty;
        }
    }
}
