using System;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// One Blackboard value that a CozyManager sets for its own session,
    /// replacing the graph's default. This is how a scene object, which a
    /// graph asset cannot reference, is assigned to a graph variable.
    /// </summary>
    [Serializable]
    internal sealed class CozyVariableOverride
    {
        /// <summary>Stable Blackboard variable ID; survives renaming.</summary>
        public string VariableID;

        /// <summary>
        /// The variable's name when the override was last edited. Only used to
        /// describe an override whose variable was deleted from the graph.
        /// </summary>
        public string VariableName;

        public CozySerializedValue Value = new CozySerializedValue();
    }
}
