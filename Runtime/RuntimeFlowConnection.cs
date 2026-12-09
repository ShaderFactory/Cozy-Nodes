using System;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// One execution-flow connection imported from a named editor output port.
    /// </summary>
    [Serializable]
    internal class RuntimeFlowConnection
    {
        public string OutputPortName;
        public string NextNodeID;
        public string NextInputPortName;

        /// <summary>
        /// Graph Toolkit IDs of the two ports this wire joins. The runtime never
        /// uses them to execute; they only let the Editor find the authored wire
        /// so it can animate the flow while the graph runs.
        /// </summary>
        public string OutputPortID;
        public string NextInputPortID;
    }
}
