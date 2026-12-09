using GameObject = UnityEngine.GameObject;
using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the GameObject a Transform belongs to.
    /// </summary>
    [CozyNodeMenu("Transform", "Get GameObject", Tooltip = "The GameObject Target belongs to.")]
    public sealed class GetGameObjectNode : CozyTransformNode
    {
        [Input("Target", Tooltip = "The Transform whose GameObject to read.")]
        public Transform Target;

        [Output("GameObject")]
        public GameObject Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            Transform target = context.GetInputValue<Transform>(nameof(Target));
            return target != null ? target.gameObject : null;
        }
    }
}
