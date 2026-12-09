using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using ShaderFactory.CozyNodes.Runtime;
using UnityEditor;
using UnityEngine;

namespace ShaderFactory.CozyNodes.Editor
{
    /// <summary>
    /// Inspector for CozyManager. It lists the graph's Blackboard variables so a
    /// scene can give this manager its own values, such as pointing a
    /// GameObject variable at a scene object. In Play Mode it also shows the
    /// live values of the running session, read-only.
    /// </summary>
    [CustomEditor(typeof(CozyManager))]
    internal sealed class CozyManagerEditor : UnityEditor.Editor
    {
        private const string OverridesPropertyName = nameof(CozyManager.VariableOverrides);

        private readonly List<KeyValuePair<string, object>> liveValues =
            new List<KeyValuePair<string, object>>();

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, OverridesPropertyName);

            CozyManager manager = (CozyManager)target;
            SerializedProperty overrides = serializedObject.FindProperty(OverridesPropertyName);

            EditorGUILayout.Space();
            DrawVariableOverrides(manager.Graph, overrides);

            serializedObject.ApplyModifiedProperties();

            if (Application.isPlaying)
            {
                EditorGUILayout.Space();
                DrawLiveValues(manager);
            }
        }

        // Keep repainting during Play Mode so live values update as the graph runs.
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }

        /// <summary>
        /// One row per Blackboard variable: a checkbox to use this manager's own
        /// value, and the value field when it is ticked. The graph default is
        /// shown otherwise. Overrides for deleted variables are listed last.
        /// </summary>
        private void DrawVariableOverrides(RuntimeCozyGraph graph, SerializedProperty overrides)
        {
            EditorGUILayout.LabelField("Variables", EditorStyles.boldLabel);

            if (graph == null)
            {
                EditorGUILayout.HelpBox("Assign a Runtime Graph to set its variables here.", MessageType.None);
                return;
            }

            if (graph.VariableDefinitions.Count == 0)
            {
                EditorGUILayout.HelpBox("This graph has no Blackboard variables.", MessageType.None);
                return;
            }

            // Values are applied when the session is created, so editing them
            // during Play Mode would only mislead.
            using (new EditorGUI.DisabledScope(Application.isPlaying))
            {
                foreach (RuntimeCozyVariableDefinition definition in graph.VariableDefinitions)
                {
                    if (definition != null)
                        DrawVariableRow(definition, overrides);
                }
            }

            DrawOrphanedOverrides(graph, overrides);
        }

        private void DrawVariableRow(RuntimeCozyVariableDefinition definition, SerializedProperty overrides)
        {
            Type valueType = string.IsNullOrEmpty(definition.ValueTypeName)
                ? null
                : Type.GetType(definition.ValueTypeName);
            int overrideIndex = FindOverrideIndex(overrides, definition.VariableID);
            bool isOverridden = overrideIndex >= 0;

            EditorGUILayout.BeginHorizontal();

            bool wantsOverride = EditorGUILayout.ToggleLeft(
                new GUIContent(definition.Name, "Tick to give this manager its own value."),
                isOverridden,
                GUILayout.Width(EditorGUIUtility.labelWidth));

            if (wantsOverride && !isOverridden)
                overrideIndex = AddOverride(overrides, definition);
            else if (!wantsOverride && isOverridden)
            {
                overrides.DeleteArrayElementAtIndex(overrideIndex);
                overrideIndex = -1;
            }

            if (overrideIndex >= 0)
            {
                SerializedProperty value = overrides
                    .GetArrayElementAtIndex(overrideIndex)
                    .FindPropertyRelative(nameof(CozyVariableOverride.Value));
                DrawValueField(value, valueType);
            }
            else
            {
                using (new EditorGUI.DisabledScope(true))
                    EditorGUILayout.LabelField(FormatValue(definition.DefaultValue.GetValue(valueType)));
            }

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Draws the field matching a variable's type. Arrays and unknown types
        /// cannot be edited here yet and say so instead.
        /// </summary>
        private void DrawValueField(SerializedProperty value, Type valueType)
        {
            if (valueType == typeof(string))
                EditorGUILayout.PropertyField(value.FindPropertyRelative("StringValue"), GUIContent.none);
            else if (valueType == typeof(int))
                EditorGUILayout.PropertyField(value.FindPropertyRelative("IntValue"), GUIContent.none);
            else if (valueType == typeof(float))
                EditorGUILayout.PropertyField(value.FindPropertyRelative("FloatValue"), GUIContent.none);
            else if (valueType == typeof(bool))
                EditorGUILayout.PropertyField(value.FindPropertyRelative("BoolValue"), GUIContent.none);
            else if (valueType == typeof(UnityEngine.Vector3))
                EditorGUILayout.PropertyField(value.FindPropertyRelative("Vector3Value"), GUIContent.none);
            else if (valueType != null && typeof(UnityEngine.Object).IsAssignableFrom(valueType))
            {
                // A manager inside a scene may point at scene objects; one saved in
                // a prefab asset may only point at other assets.
                bool allowSceneObjects = !EditorUtility.IsPersistent(target);
                SerializedProperty objectValue = value.FindPropertyRelative("ObjectValue");
                objectValue.objectReferenceValue = EditorGUILayout.ObjectField(
                    objectValue.objectReferenceValue,
                    valueType,
                    allowSceneObjects);
            }
            else
                EditorGUILayout.LabelField("This type can't be set in the Inspector yet.");
        }

        /// <summary>
        /// Lists overrides whose variable was deleted from the graph, with a
        /// button to remove each. They are ignored at runtime meanwhile.
        /// </summary>
        private static void DrawOrphanedOverrides(RuntimeCozyGraph graph, SerializedProperty overrides)
        {
            for (int index = overrides.arraySize - 1; index >= 0; index--)
            {
                SerializedProperty element = overrides.GetArrayElementAtIndex(index);
                string variableID = element.FindPropertyRelative(nameof(CozyVariableOverride.VariableID)).stringValue;
                if (graph.VariableDefinitions.Exists(definition => definition != null && definition.VariableID == variableID))
                    continue;

                string variableName = element.FindPropertyRelative(nameof(CozyVariableOverride.VariableName)).stringValue;
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.HelpBox($"'{variableName}' is no longer in the graph; its value is ignored.", MessageType.Warning);
                if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    overrides.DeleteArrayElementAtIndex(index);
                EditorGUILayout.EndHorizontal();
            }
        }

        private static int FindOverrideIndex(SerializedProperty overrides, string variableID)
        {
            for (int index = 0; index < overrides.arraySize; index++)
            {
                SerializedProperty element = overrides.GetArrayElementAtIndex(index);
                if (element.FindPropertyRelative(nameof(CozyVariableOverride.VariableID)).stringValue == variableID)
                    return index;
            }

            return -1;
        }

        /// <summary>
        /// Adds an override that starts from the graph's default, so ticking the
        /// box changes nothing until the value is edited.
        /// </summary>
        private static int AddOverride(SerializedProperty overrides, RuntimeCozyVariableDefinition definition)
        {
            int index = overrides.arraySize;
            overrides.InsertArrayElementAtIndex(index);

            SerializedProperty element = overrides.GetArrayElementAtIndex(index);
            element.FindPropertyRelative(nameof(CozyVariableOverride.VariableID)).stringValue = definition.VariableID;
            element.FindPropertyRelative(nameof(CozyVariableOverride.VariableName)).stringValue = definition.Name;

            SerializedProperty value = element.FindPropertyRelative(nameof(CozyVariableOverride.Value));
            CozySerializedValue graphDefault = definition.DefaultValue;
            value.FindPropertyRelative("StringValue").stringValue = graphDefault?.StringValue;
            value.FindPropertyRelative("IntValue").intValue = graphDefault?.IntValue ?? 0;
            value.FindPropertyRelative("FloatValue").floatValue = graphDefault?.FloatValue ?? 0f;
            value.FindPropertyRelative("BoolValue").boolValue = graphDefault != null && graphDefault.BoolValue;
            value.FindPropertyRelative("Vector3Value").vector3Value =
                graphDefault?.Vector3Value ?? UnityEngine.Vector3.zero;
            value.FindPropertyRelative("ObjectValue").objectReferenceValue = graphDefault?.ObjectValue;
            value.FindPropertyRelative("ArrayElements").ClearArray();
            return index;
        }

        private void DrawLiveValues(CozyManager manager)
        {
            EditorGUILayout.LabelField("Blackboard (live)", EditorStyles.boldLabel);

            CozyRuntimeVariables variables = manager.Session?.RootVariables;
            if (variables == null)
            {
                EditorGUILayout.HelpBox("This graph is not running.", MessageType.None);
                return;
            }

            variables.GetNamedValues(liveValues);
            if (liveValues.Count == 0)
            {
                EditorGUILayout.HelpBox("This graph has no Blackboard variables.", MessageType.None);
                return;
            }

            foreach (KeyValuePair<string, object> variable in liveValues)
                EditorGUILayout.LabelField(variable.Key, FormatValue(variable.Value));
        }

        /// <summary>
        /// Turns a Blackboard value into short readable text. Arrays are shown
        /// as a bracketed list, and numbers use invariant formatting.
        /// </summary>
        private static string FormatValue(object value)
        {
            switch (value)
            {
                case null:
                    return "(none)";
                case UnityEngine.Object unityObject:
                    return unityObject != null ? unityObject.name : "(none)";
                case string text:
                    return "\"" + text + "\"";
                case IFormattable formattable:
                    return formattable.ToString(null, CultureInfo.InvariantCulture);
                case IEnumerable items:
                    List<string> parts = new List<string>();
                    foreach (object item in items)
                        parts.Add(FormatValue(item));
                    return "[" + string.Join(", ", parts) + "]";
                default:
                    return value.ToString();
            }
        }
    }
}
