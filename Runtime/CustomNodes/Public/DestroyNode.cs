using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Destroys a GameObject, optionally after a delay, then continues at once.
    /// </summary>
    [CozyNodeMenu("GameObject", "Destroy", Tooltip = "Destroys Target after Delay seconds. The flow continues immediately.")]
    [FlowInput]
    [FlowOutput]
    public sealed class DestroyNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to destroy.")]
        public GameObject Target;

        [Input("Delay", Tooltip = "Seconds to wait before destroying. 0 destroys at the end of this frame.")]
        public float Delay;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Destroy needs a Target GameObject.");

            float delay = UnityEngine.Mathf.Max(0f, context.GetInputValue<float>(nameof(Delay)));
            UnityEngine.Object.Destroy(target, delay);
            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
