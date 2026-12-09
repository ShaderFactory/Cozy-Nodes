using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Moves a GameObject to a layer chosen by name, then continues.
    /// </summary>
    [CozyNodeMenu("GameObject", "Set Layer", Tooltip = "Moves Target to the named layer, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetLayerNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to move.")]
        public GameObject Target;

        [Input("Layer Name", Tooltip = "A layer from the project's Tags and Layers settings.")]
        public string LayerName = "Default";

        [Input("Include Children", Tooltip = "Also moves every child, grandchild and so on.")]
        public bool IncludeChildren;

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Layer needs a Target GameObject.");

            string layerName = context.GetInputValue<string>(nameof(LayerName));
            int layer = UnityEngine.LayerMask.NameToLayer(layerName);
            if (layer < 0)
                return CozyNodeExecutionResult.Fail($"Set Layer: the layer '{layerName}' is not defined in Tags and Layers.");

            if (context.GetInputValue<bool>(nameof(IncludeChildren)))
            {
                foreach (UnityEngine.Transform child in target.GetComponentsInChildren<UnityEngine.Transform>(true))
                    child.gameObject.layer = layer;
            }
            else
                target.layer = layer;

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
