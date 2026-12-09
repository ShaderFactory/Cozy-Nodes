using GameObject = UnityEngine.GameObject;
using Transform = UnityEngine.Transform;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the GameObject the graph runs on, like "this" in a script. It is
    /// empty for a session created in code without an Owner.
    /// </summary>
    [CozyNodeMenu("GameObject", "Self", Tooltip = "The GameObject (and its Transform) whose Graph Manager runs this graph.")]
    public sealed class SelfNode : CozyGameObjectNode
    {
        [Output("GameObject")]
        public GameObject Self;

        [Output("Transform")]
        public Transform Transform;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            GameObject owner = context.Session?.Owner;

            switch (outputPortName)
            {
                case nameof(Self):
                    return owner;
                case nameof(Transform):
                    // Unity's null check also covers a destroyed owner.
                    return owner != null ? owner.transform : null;
                default:
                    return null;
            }
        }
    }
}
