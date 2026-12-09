using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Finds an active GameObject in the loaded scenes by tag.
    /// </summary>
    [CozyNodeMenu("GameObject", "Find By Tag", Tooltip = "An active GameObject tagged Tag, or nothing.")]
    public sealed class FindWithTagNode : CozyGameObjectNode
    {
        [Input("Tag", Tooltip = "The tag to look for, such as Player.")]
        public string Tag = "Player";

        [Output("GameObject")]
        public GameObject Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            string tag = context.GetInputValue<string>(nameof(Tag));
            if (string.IsNullOrEmpty(tag))
                return null;

            try
            {
                return GameObject.FindWithTag(tag);
            }
            catch (UnityEngine.UnityException)
            {
                // Unity throws for a tag missing from the Tags and Layers settings.
                return null;
            }
        }
    }
}
