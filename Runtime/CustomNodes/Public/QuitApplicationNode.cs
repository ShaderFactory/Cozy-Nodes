using UnityEngine;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Closes the application and ends the graph. In the Unity Editor it stops
    /// Play Mode instead, since Application.Quit is ignored there.
    /// </summary>
    [CozyNodeMenu(
        "Application",
        "Quit Application",
        Tooltip = "Closes the game. In the Editor, stops Play Mode.")]
    [CozyFlowTerminal]
    [FlowInput]
    public sealed class QuitApplicationNode : CozyNode
    {
        public override CozyNodeExecutionResult Execute(CozyNodeContext context)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
            return CozyNodeExecutionResult.Finish();
        }
    }
}
