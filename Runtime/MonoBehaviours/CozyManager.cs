using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Unity host for a CozyGraphSession. Use this component when a scene should
    /// start and update a graph automatically; game code can instead create a
    /// CozyGraphSession directly without a GameObject.
    /// </summary>
    [AddComponentMenu("Cozy Nodes/Graphs/Graph Manager")]
    public class CozyManager : MonoBehaviour
    {
        [SerializeField] private RuntimeCozyGraph RuntimeGraph;

        /// <summary>
        /// Blackboard values this manager sets for its own session, edited in
        /// the Inspector. They are applied before the graph starts.
        /// </summary>
        [SerializeField] internal List<CozyVariableOverride> VariableOverrides =
            new List<CozyVariableOverride>();

        /// <summary>The graph asset this Unity host runs.</summary>
        public RuntimeCozyGraph Graph => RuntimeGraph;

        public CozyGraphSession Session { get; private set; }
        public event Action<CozyEvent> EventInvoked;
        public event Action<RuntimeCozyGraph, string> FlowNodeExecuting;

        internal static event Action<CozyManager, RuntimeCozyGraph, string> AnyFlowNodeExecuting;

        /// <summary>
        /// Raised for every flow wire any manager follows, with the Graph Toolkit
        /// IDs of the wire's output and input ports. Editor visualization only.
        /// </summary>
        internal static event Action<CozyManager, RuntimeCozyGraph, string, string> AnyFlowWireFollowed;

        /// <summary>
        /// Raised when any manager's flow starts or stops waiting on a node.
        /// Editor visualization only.
        /// </summary>
        internal static event Action<CozyManager, RuntimeCozyGraph, string, bool> AnyFlowNodeWaitingChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticExecutionObservers()
        {
            AnyFlowNodeExecuting = null;
            AnyFlowWireFollowed = null;
            AnyFlowNodeWaitingChanged = null;
        }

        private void Awake()
        {
            Session = new CozyGraphSession(RuntimeGraph) { Owner = gameObject };
            Session.EventInvoked += HandleEventInvoked;
            Session.FlowNodeExecuting += HandleFlowNodeExecuting;
            Session.FlowWireFollowed += HandleFlowWireFollowed;
            Session.FlowNodeWaitingChanged += HandleFlowNodeWaitingChanged;
            ApplyVariableOverrides();
        }

        /// <summary>
        /// Writes this manager's Inspector values into its session's Blackboard,
        /// replacing the graph defaults. Overrides for variables that no longer
        /// exist in the graph are skipped; the Inspector offers to remove them.
        /// </summary>
        private void ApplyVariableOverrides()
        {
            if (RuntimeGraph == null)
                return;

            foreach (CozyVariableOverride variableOverride in VariableOverrides)
            {
                if (variableOverride == null ||
                    !TryFindVariableDefinition(variableOverride.VariableID, out RuntimeCozyVariableDefinition definition))
                    continue;

                Type valueType = string.IsNullOrEmpty(definition.ValueTypeName)
                    ? null
                    : Type.GetType(definition.ValueTypeName);
                object value = variableOverride.Value.GetValue(valueType);

                if (!Session.TrySetBlackboardValue(definition.VariableID, value, out string errorMessage))
                    Debug.LogWarning($"Could not apply the Inspector value of '{definition.Name}': {errorMessage}", this);
            }
        }

        private bool TryFindVariableDefinition(string variableID, out RuntimeCozyVariableDefinition definition)
        {
            foreach (RuntimeCozyVariableDefinition candidate in RuntimeGraph.VariableDefinitions)
            {
                if (candidate != null && candidate.VariableID == variableID)
                {
                    definition = candidate;
                    return true;
                }
            }

            definition = null;
            return false;
        }

        private void Start()
        {
            Session?.RunGraph();
        }

        private void Update()
        {
            Session?.Update(Time.deltaTime);
        }

        private void LateUpdate()
        {
            Session?.LateUpdate();
        }

        private void OnDestroy()
        {
            if (Session == null)
                return;

            Session.EventInvoked -= HandleEventInvoked;
            Session.FlowNodeExecuting -= HandleFlowNodeExecuting;
            Session.FlowWireFollowed -= HandleFlowWireFollowed;
            Session.FlowNodeWaitingChanged -= HandleFlowNodeWaitingChanged;
            Session = null;
        }

        /// <summary>Runs this graph's default On Graph Start entry.</summary>
        public bool RunGraph()
        {
            return Session != null && Session.RunGraph();
        }

        public void Trigger(string triggerName)
        {
            Session?.Trigger(triggerName);
        }

        /// <summary>
        /// Delivers a named event to this graph's active waits and On Event
        /// entries. Use this when code targets one known graph host; use
        /// CozyGraphGlobalEvents.Emit for a broadcast to every live session.
        /// </summary>
        public void DispatchEvent(string eventName)
        {
            Session?.DispatchEvent(eventName);
        }

        public bool RunCustomEvent(string eventName)
        {
            if (Session == null)
            {
                Debug.LogWarning("Cozy Graph is not ready yet.");
                return false;
            }

            return Session.RunCustomEvent(eventName);
        }

        public void InvokeEvent(CozyEvent cozyEvent)
        {
            Session?.InvokeEvent(cozyEvent);
        }

        public bool TryGetBlackboardValue(string variableID, out object value)
        {
            if (Session == null)
            {
                value = null;
                return false;
            }

            return Session.TryGetBlackboardValue(variableID, out value);
        }

        public bool TrySetBlackboardValue(
            string variableID,
            object value,
            out string errorMessage)
        {
            if (Session == null)
            {
                errorMessage = "Cozy Graph is not ready yet.";
                return false;
            }

            return Session.TrySetBlackboardValue(variableID, value, out errorMessage);
        }

        private void HandleEventInvoked(CozyEvent cozyEvent)
        {
            EventInvoked?.Invoke(cozyEvent);
        }

        private void HandleFlowNodeExecuting(RuntimeCozyGraph graph, string nodeID)
        {
            FlowNodeExecuting?.Invoke(graph, nodeID);
            AnyFlowNodeExecuting?.Invoke(this, graph, nodeID);
        }

        private void HandleFlowWireFollowed(RuntimeCozyGraph graph, string outputPortID, string inputPortID)
        {
            AnyFlowWireFollowed?.Invoke(this, graph, outputPortID, inputPortID);
        }

        private void HandleFlowNodeWaitingChanged(RuntimeCozyGraph graph, string nodeID, bool isWaiting)
        {
            AnyFlowNodeWaitingChanged?.Invoke(this, graph, nodeID, isWaiting);
        }
    }
}
