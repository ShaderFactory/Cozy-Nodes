using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Finds an active GameObject in the loaded scenes by name.
    /// </summary>
    [CozyNodeMenu("GameObject", "Find By Name", Tooltip = "The first active GameObject called Name, or nothing. Searching is slow; prefer a variable set in the Graph Manager.")]
    public sealed class FindGameObjectNode : CozyGameObjectNode
    {
        [Input("Name", Tooltip = "The name to look for. A path such as Parent/Child also works.")]
        public string Name;

        [Output("GameObject")]
        public GameObject Result;

        public override object GetValue(CozyNodeContext context, string outputPortName)
        {
            if (outputPortName != nameof(Result))
                return null;

            string name = context.GetInputValue<string>(nameof(Name));
            return string.IsNullOrEmpty(name) ? null : GameObject.Find(name);
        }
    }
}
