using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Gives the layer of a GameObject as its number and its name.
    /// </summary>
    [CozyNodeMenu("GameObject", "Get Layer", Tooltip = "The layer of Target, as a number and a name.")]
    public sealed class GetLayerNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject whose layer to read.")]
        public GameObject Target;

        [Output("Layer", Tooltip = "The layer number, 0 to 31.")]
        public int Layer;

        [Output("Layer Name")]
        public string LayerName;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            int layer = target != null ? target.layer : 0;

            switch (outputPortName)
            {
                case nameof(Layer):
                    return layer;
                case nameof(LayerName):
                    return target != null ? UnityEngine.LayerMask.LayerToName(layer) : string.Empty;
                default:
                    return null;
            }
        }
    }
}
