using GameObject = UnityEngine.GameObject;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Changes the tag of a GameObject, then continues. The tag must already exist
    /// in the project's Tags and Layers settings.
    /// </summary>
    [CozyNodeMenu("GameObject", "Set Tag", Tooltip = "Gives Target a tag from the project's Tags and Layers settings, then continues.")]
    [FlowInput]
    [FlowOutput]
    public sealed class SetTagNode : CozyGameObjectNode
    {
        [Input("Target", Tooltip = "The GameObject to tag.")]
        public GameObject Target;

        [Input("Tag", Tooltip = "An existing tag, such as Player.")]
        public string Tag = "Untagged";

        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
            GameObject target = context.GetInputValue<GameObject>(nameof(Target));
            if (target == null)
                return CozyNodeExecutionResult.Fail("Set Tag needs a Target GameObject.");

            string tag = context.GetInputValue<string>(nameof(Tag));
            try
            {
                target.tag = tag;
            }
            catch (UnityEngine.UnityException)
            {
                // Unity throws for a tag missing from the Tags and Layers settings.
                return CozyNodeExecutionResult.Fail($"Set Tag: the tag '{tag}' is not defined in Tags and Layers.");
            }

            return CozyNodeExecutionResult.ContinueWith("out");
        }
    }
}
