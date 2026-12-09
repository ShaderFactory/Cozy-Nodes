using System;
using UnityEngine;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Owns one isolated execution of a Cozy graph. The imported graph remains
    /// immutable data; variables, node instances, waits, and flow state belong
    /// to this session alone.
    /// </summary>
    public sealed class CozyGraphSession
    {
        private readonly CozyGraphRunner graphRunner;

        public RuntimeCozyGraph Graph { get; private set; }

        /// <summary>
        /// The GameObject this graph runs on, given to the Self node. A
        /// CozyManager sets it to its own GameObject; a session created in code
        /// may set it, and leaves it empty otherwise.
        /// </summary>
        public GameObject Owner { get; set; }
        internal CozyRuntimeVariables RuntimeVariables { get; private set; }

        /// <summary>
        /// The top-level graph's Blackboard values, whichever flow is active.
        /// Used by the CozyManager Inspector to show live values.
        /// </summary>
        internal CozyRuntimeVariables RootVariables => graphRunner.RootVariables;
        internal CozyExecutionFlow ActiveExecutionFlow { get; private set; }

        public event Action<RuntimeCozyGraph, string> FlowNodeExecuting;
        public event Action<CozyEvent> EventInvoked;

        /// <summary>
        /// Raised with a graph and the Graph Toolkit IDs of the output and input
        /// ports of each flow wire followed. Internal because it exists only for
        /// Editor visualization.
        /// </summary>
        internal event Action<RuntimeCozyGraph, string, string> FlowWireFollowed;

        /// <summary>
        /// Raised with a graph, a node ID and whether a flow is now waiting on
        /// that node. Internal because it exists only for Editor visualization.
        /// </summary>
        internal event Action<RuntimeCozyGraph, string, bool> FlowNodeWaitingChanged;

        public CozyGraphSession(RuntimeCozyGraph graph)
        {
            graphRunner = new CozyGraphRunner(this);
            graphRunner.FlowNodeExecuting += HandleFlowNodeExecuting;
            graphRunner.FlowWireFollowed += HandleFlowWireFollowed;
            graphRunner.FlowNodeWaitingChanged += HandleFlowNodeWaitingChanged;
            CozyGraphGlobalEvents.RegisterSession(this);
            Initialize(graph);
        }

        /// <summary>Resets this execution to begin using the supplied graph.</summary>
        public bool Initialize(RuntimeCozyGraph graph)
        {
            // Let the old flow release its own node state before this session
            // forgets the instances that belonged to it.
            graphRunner.Stop();
            Graph = graph;
            return graphRunner.Initialize(graph);
        }

        /// <summary>Runs the graph's default On Graph Start entry.</summary>
        public bool RunGraph() => graphRunner.RunOnStart();

        public bool RunCustomEvent(string eventName) => graphRunner.RunCustomEvent(eventName);

        /// <summary>
        /// Delivers an event both to matching Wait For Event nodes and to named
        /// On Event entries in every active scope of this graph session.
        /// </summary>
        public void DispatchEvent(string eventName) => graphRunner.DispatchEvent(eventName);

        public void Update(float deltaTime)
        {
            graphRunner.Update(deltaTime);
            graphRunner.RunOnUpdate();
        }

        public void LateUpdate() => graphRunner.RunOnLateUpdate();

        public void Trigger(string triggerName) => graphRunner.Trigger(triggerName);

        public void Stop() => graphRunner.Stop();

        /// <summary>
        /// Finds the stable ID of a top-level Blackboard variable by its name, so
        /// game code without a CozyManager can assign values, for example a
        /// scene GameObject, through <see cref="TrySetBlackboardValue"/>.
        /// </summary>
        public bool TryGetVariableID(string variableName, out string variableID)
        {
            if (Graph != null && Graph.VariableDefinitions != null)
            {
                foreach (RuntimeCozyVariableDefinition definition in Graph.VariableDefinitions)
                {
                    if (definition != null && definition.Name == variableName)
                    {
                        variableID = definition.VariableID;
                        return true;
                    }
                }
            }

            variableID = null;
            return false;
        }

        /// <summary>
        /// Reads one Blackboard value from this execution. The identifier is the
        /// stable variable ID, normally obtained from an input variable port.
        /// </summary>
        public bool TryGetBlackboardValue(string variableID, out object value)
        {
            if (RuntimeVariables == null)
            {
                value = null;
                return false;
            }

            return RuntimeVariables.TryGetValue(variableID, out value);
        }

        /// <summary>
        /// Changes one Blackboard value only in this session. It never writes
        /// back into the imported graph asset.
        /// </summary>
        public bool TrySetBlackboardValue(
            string variableID,
            object value,
            out string errorMessage)
        {
            if (RuntimeVariables == null)
            {
                errorMessage = "The Cozy graph session has no Blackboard variables.";
                return false;
            }

            return RuntimeVariables.TrySetValue(variableID, value, out errorMessage);
        }

        public void InvokeEvent(CozyEvent cozyEvent)
        {
            if (cozyEvent == null)
            {
                Debug.LogWarning("Tried to invoke a missing Cozy event.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cozyEvent.EventName))
            {
                Debug.LogWarning("Tried to invoke a Cozy event without a name.");
                return;
            }

            EventInvoked?.Invoke(cozyEvent);
            CozyGraphGlobalEvents.Publish(cozyEvent);
        }

        internal CozyNode GetOrCreateCustomNode(RuntimeCozyNode runtimeNode, Type nodeType)
        {
            if (ActiveExecutionFlow == null)
                return null;

            return ActiveExecutionFlow.GetOrCreateCustomNode(runtimeNode, nodeType);
        }

        internal CozyContext GetOrCreateContext(RuntimeCozyContextNode runtimeContext, Type contextType)
        {
            if (ActiveExecutionFlow == null)
                return null;

            return ActiveExecutionFlow.GetOrCreateContext(runtimeContext, contextType);
        }

        internal CozyBlock GetOrCreateBlock(RuntimeCozyBlock runtimeBlock, Type blockType)
        {
            if (ActiveExecutionFlow == null)
                return null;

            return ActiveExecutionFlow.GetOrCreateBlock(runtimeBlock, blockType);
        }

        internal void ActivateExecutionFlow(
            CozyExecutionFlow flow,
            CozyRuntimeVariables fallbackVariables = null)
        {
            ActiveExecutionFlow = flow;
            RuntimeVariables = flow?.ActiveFrame?.Variables ?? fallbackVariables;
        }

        internal bool TryGetSubgraphOutputValue(
            RuntimeCozySubgraphNode subgraphNode,
            string outputPortName,
            out object value)
        {
            return graphRunner.TryGetSubgraphOutputValue(subgraphNode, outputPortName, out value);
        }

        private void HandleFlowNodeExecuting(RuntimeCozyNode node)
        {
            if (node == null || string.IsNullOrEmpty(node.NodeID))
                return;

            RuntimeCozyGraph nodeGraph = node.Graph ?? Graph;
            if (nodeGraph != null)
                FlowNodeExecuting?.Invoke(nodeGraph, node.NodeID);
        }

        private void HandleFlowWireFollowed(RuntimeCozyNode fromNode, RuntimeFlowConnection connection)
        {
            // Graphs imported before port IDs were recorded have none; there is
            // simply no wire to show for them until they are reimported.
            if (fromNode == null ||
                connection == null ||
                string.IsNullOrEmpty(connection.OutputPortID) ||
                string.IsNullOrEmpty(connection.NextInputPortID))
                return;

            RuntimeCozyGraph nodeGraph = fromNode.Graph ?? Graph;
            if (nodeGraph != null)
                FlowWireFollowed?.Invoke(nodeGraph, connection.OutputPortID, connection.NextInputPortID);
        }

        private void HandleFlowNodeWaitingChanged(RuntimeCozyNode node, bool isWaiting)
        {
            if (node == null || string.IsNullOrEmpty(node.NodeID))
                return;

            RuntimeCozyGraph nodeGraph = node.Graph ?? Graph;
            if (nodeGraph != null)
                FlowNodeWaitingChanged?.Invoke(nodeGraph, node.NodeID, isWaiting);
        }
    }
}
