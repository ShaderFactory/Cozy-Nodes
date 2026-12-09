using System;
using System.Collections.Generic;
using ShaderFactory.CozyNodes.Runtime;
using UnityEditor;
using UnityEngine;
using Unity.GraphToolkit.Editor.GraphVisualization;

namespace ShaderFactory.CozyNodes.Editor
{
    /// <summary>
    /// Bridges Cozy's runtime flow notifications to Graph Toolkit's supported
    /// visualization API: each flow node pulses as it runs, and each flow wire
    /// animates as execution travels along it. It never reaches into Graph
    /// Toolkit's internal views and has no effect when the authored graph is
    /// not open.
    /// </summary>
    [InitializeOnLoad]
    internal static class CozyGraphExecutionVisualizer
    {
        private const double PulseDurationSeconds = 0.28;
        private const float PulseAnimationSpeed = 3f;

        // Wires keep animating a little longer than nodes so the travelling
        // segment is visible even when the next node runs on the same frame.
        private const double WirePulseDurationSeconds = 0.6;
        private const float WireAnimationSpeed = 2f;

        /// <summary>
        /// One running animation, on either a node or a wire. Graph Toolkit's
        /// Motion API loops until stopped, so each pulse remembers when to stop.
        /// </summary>
        private sealed class ActivePulse
        {
            public Context Context;
            public bool IsWire;
            public NodeReference Node;
            public WireReference Wire;
            public double EndsAt;

            public void Stop()
            {
                if (!Context.IsValid)
                    return;

                if (IsWire)
                    Context.Motion.Stop(Wire);
                else
                    Context.Motion.Stop(Node);
            }
        }

        private static readonly Dictionary<string, ActivePulse> activePulses =
            new Dictionary<string, ActivePulse>();
        private static readonly List<string> expiredPulseKeys = new List<string>();

        // Graph Toolkit only reports a context as active after someone has
        // registered one for the graph, so Cozy creates its own the first time a
        // graph runs and keeps it until Play Mode ends.
        private static readonly Dictionary<Hash128, Context> ownedContexts =
            new Dictionary<Hash128, Context>();

        static CozyGraphExecutionVisualizer()
        {
            EditorApplication.update += Update;
            EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
        }

        // Subscribe after the runtime package clears static subscribers and before
        // scene objects run. This also works when Fast Enter Play Mode is enabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void SubscribeToRuntimeExecution()
        {
            CozyManager.AnyFlowNodeExecuting -= HandleFlowNodeExecuting;
            CozyManager.AnyFlowNodeExecuting += HandleFlowNodeExecuting;
            CozyManager.AnyFlowWireFollowed -= HandleFlowWireFollowed;
            CozyManager.AnyFlowWireFollowed += HandleFlowWireFollowed;
            CozyManager.AnyFlowNodeWaitingChanged -= HandleFlowNodeWaitingChanged;
            CozyManager.AnyFlowNodeWaitingChanged += HandleFlowNodeWaitingChanged;
        }

        private static void HandlePlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                SubscribeToRuntimeExecution();
                return;
            }

            if (state != PlayModeStateChange.ExitingPlayMode &&
                state != PlayModeStateChange.EnteredEditMode)
                return;

            CozyManager.AnyFlowNodeExecuting -= HandleFlowNodeExecuting;
            CozyManager.AnyFlowWireFollowed -= HandleFlowWireFollowed;
            CozyManager.AnyFlowNodeWaitingChanged -= HandleFlowNodeWaitingChanged;
            StopAllPulses();
        }

        private static void HandleFlowNodeExecuting(
            CozyManager manager,
            RuntimeCozyGraph runtimeGraph,
            string nodeID)
        {
            PulseNode(runtimeGraph, nodeID, EditorApplication.timeSinceStartup + PulseDurationSeconds);
        }

        /// <summary>
        /// Keeps a node animating for as long as a flow waits on it, such as Wait
        /// For Seconds or Wait For Trigger, then lets it fade out normally.
        /// </summary>
        private static void HandleFlowNodeWaitingChanged(
            CozyManager manager,
            RuntimeCozyGraph runtimeGraph,
            string nodeID,
            bool isWaiting)
        {
            double endsAt = isWaiting
                ? double.PositiveInfinity
                : EditorApplication.timeSinceStartup + PulseDurationSeconds;
            PulseNode(runtimeGraph, nodeID, endsAt);
        }

        /// <summary>
        /// Starts or extends the animation on one node until the given editor time.
        /// </summary>
        private static void PulseNode(RuntimeCozyGraph runtimeGraph, string nodeID, double endsAt)
        {
            if (string.IsNullOrEmpty(nodeID) ||
                !TryParseHash128(nodeID, out Hash128 graphNodeID) ||
                !TryGetOpenGraphContext(runtimeGraph, out Context context))
                return;

            NodeReference node = context.GetNodeReference(graphNodeID);
            context.Motion.Play(node, PulseAnimationSpeed);

            string pulseKey = context.VisualizationContextID + ":" + graphNodeID;
            if (!activePulses.TryGetValue(pulseKey, out ActivePulse pulse))
            {
                pulse = new ActivePulse
                {
                    Context = context,
                    Node = node
                };
                activePulses.Add(pulseKey, pulse);
            }

            pulse.EndsAt = endsAt;
        }

        private static void HandleFlowWireFollowed(
            CozyManager manager,
            RuntimeCozyGraph runtimeGraph,
            string outputPortID,
            string inputPortID)
        {
            if (!TryParseHash128(outputPortID, out Hash128 outputPortHash) ||
                !TryParseHash128(inputPortID, out Hash128 inputPortHash) ||
                !TryGetOpenGraphContext(runtimeGraph, out Context context))
                return;

            WireReference wire;
            try
            {
                wire = context.GetWireReference(outputPortHash, inputPortHash);
            }
            catch (ArgumentException)
            {
                // The graph was edited since it was imported and this wire no
                // longer exists. Execution is unaffected; there is just nothing
                // to animate.
                return;
            }

            context.Motion.Play(wire, WireAnimationSpeed);

            string pulseKey = context.VisualizationContextID + ":" + outputPortID + ">" + inputPortID;
            if (!activePulses.TryGetValue(pulseKey, out ActivePulse pulse))
            {
                pulse = new ActivePulse
                {
                    Context = context,
                    IsWire = true,
                    Wire = wire
                };
                activePulses.Add(pulseKey, pulse);
            }

            pulse.EndsAt = EditorApplication.timeSinceStartup + WirePulseDurationSeconds;
        }

        /// <summary>
        /// Finds the visualization context of the authored graph a runtime graph
        /// was imported from, but only while that graph is open in an editor window.
        /// </summary>
        private static bool TryGetOpenGraphContext(RuntimeCozyGraph runtimeGraph, out Context context)
        {
            context = null;
            if (runtimeGraph == null ||
                string.IsNullOrEmpty(runtimeGraph.SourceGraphID) ||
                !TryParseHash128(runtimeGraph.SourceGraphID, out Hash128 graphID))
                return false;

            context = Registry.GetActiveContext(graphID) ?? GetOrCreateOwnedContext(graphID);
            return context != null && context.IsValid && context.IsGraphLoaded;
        }

        private static Context GetOrCreateOwnedContext(Hash128 graphID)
        {
            if (ownedContexts.TryGetValue(graphID, out Context context) && context.IsValid)
                return context;

            context = Registry.CreateVisualizationContext(graphID);
            ownedContexts[graphID] = context;
            return context;
        }

        private static bool TryParseHash128(string value, out Hash128 hash)
        {
            try
            {
                hash = Hash128.Parse(value);
                return true;
            }
            catch (ArgumentException)
            {
                hash = default;
                return false;
            }
        }

        private static void Update()
        {
            if (activePulses.Count == 0)
                return;

            double now = EditorApplication.timeSinceStartup;
            expiredPulseKeys.Clear();

            foreach (KeyValuePair<string, ActivePulse> pair in activePulses)
            {
                ActivePulse pulse = pair.Value;
                if (now < pulse.EndsAt && pulse.Context.IsValid && pulse.Context.IsGraphLoaded)
                    continue;

                pulse.Stop();
                expiredPulseKeys.Add(pair.Key);
            }

            foreach (string key in expiredPulseKeys)
                activePulses.Remove(key);
        }

        /// <summary>
        /// Stops every running animation and releases the contexts Cozy created.
        /// </summary>
        private static void StopAllPulses()
        {
            foreach (ActivePulse pulse in activePulses.Values)
                pulse.Stop();

            activePulses.Clear();
            expiredPulseKeys.Clear();

            foreach (Context context in ownedContexts.Values)
            {
                if (context.IsValid)
                    context.Dispose();
            }

            ownedContexts.Clear();
        }
    }
}
