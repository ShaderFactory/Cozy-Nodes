using GameObject = UnityEngine.GameObject;
using Transform = UnityEngine.Transform;
using Vector3 = UnityEngine.Vector3;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Creates a copy of a GameObject or prefab, then continues. The copy is
    /// available on the Instance output afterwards.
    /// </summary>
    [CozyNodeMenu("GameObject", "Instantiate", Tooltip = "Creates a copy of Original at Position, then continues. Instance gives the new copy.")]
    [FlowInput]
    [FlowOutput]
    public sealed class InstantiateNode : CozyGameObjectNode
    {
        [Input("Original", Tooltip = "The prefab or GameObject to copy.")]
        public GameObject Original;

        [Input("Position", Tooltip = "Where to place the copy, in world space.")]
        public Vector3 Position;

        [Input("Rotation", Tooltip = "The copy's rotation as Euler angles in degrees, in world space.")]
        public Vector3 Rotation;

        [Input("Parent", Tooltip = "Optional. The copy becomes a child of this Transform.")]
        public Transform Parent;

        [Output("Instance", Tooltip = "The copy made the last time this node ran.")]
        public GameObject Instance;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            return outputPortName == nameof(Instance) ? Instance : null;
        }

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            GameObject original = context.GetInputValue<GameObject>(nameof(Original));
            if (original == null)
                return CozyNodeExecutionResult.Fail("Instantiate needs an Original GameObject.");

            Instance = UnityEngine.Object.Instantiate(
                original,
                context.GetInputValue<Vector3>(nameof(Position)),
                UnityEngine.Quaternion.Euler(context.GetInputValue<Vector3>(nameof(Rotation))),
                context.GetInputValue<Transform>(nameof(Parent)));

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
