using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ShaderFactory.CozyNodes.Runtime;
using UnityEditor;
using UnityEngine;

namespace ShaderFactory.CozyNodes.Editor
{
    /// <summary>
    /// Generates small editor-only adapters for game-authored CozyNode classes.
    ///
    /// Graph Toolkit's native item library discovers concrete editor Node types
    /// at compile time. A CozyNode deliberately stays in a runtime assembly, so
    /// this generator bridges the two assemblies without asking game developers
    /// to write a second class or to reference UnityEditor themselves.
    /// </summary>
    [InitializeOnLoad]
    internal static class CozyNodeAdapterGenerator
    {
        private const string GeneratedRootAssetPath = "Assets/CozyNodes.Generated";
        private const string GeneratedFolderAssetPath = GeneratedRootAssetPath + "/Editor";

        /// <summary>Custom asset dependency that .cozygraph imports declare.</summary>
        internal const string AdaptersDependencyName = "ShaderFactory.CozyNodes/GeneratedAdapters";
        private const string AdaptersDependencySessionKey = "ShaderFactory.CozyNodes.GeneratedAdaptersHash";
        private const string GeneratedFileName = "CozyNodeAdapters.g.cs";
        private const string GeneratedStyleFolderName = "Styles";
        private const string GeneratedStyleFilePrefix = "CozyNodeStyle_";
        private const string GeneratedNamespace = "ShaderFactory.CozyNodes.Generated";

        private static bool generationQueued;

        static CozyNodeAdapterGenerator()
        {
            ScheduleGeneration();
        }

        /// <summary>
        /// Queues one generation pass after Unity is ready to inspect loaded
        /// assemblies. Repeated asset imports share the same queued pass.
        /// </summary>
        internal static void ScheduleGeneration()
        {
            if (generationQueued)
                return;

            generationQueued = true;
            EditorApplication.delayCall += GenerateWhenUnityIsReady;
        }

        /// <summary>
        /// Keeps generated code from scheduling a redundant generation pass when
        /// Unity imports the file that this generator just wrote.
        /// </summary>
        internal static bool IsGeneratedAssetPath(string assetPath)
        {
            return assetPath.StartsWith(GeneratedFolderAssetPath, StringComparison.Ordinal);
        }

        private static void GenerateWhenUnityIsReady()
        {
            generationQueued = false;

            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                ScheduleGeneration();
                return;
            }

            GenerateAdapters();
        }

        private static void GenerateAdapters()
        {
            List<Type> nodeTypes = FindSupportedNodeTypes();
            List<Type> contextTypes = FindSupportedContextTypes();
            List<Type> blockTypes = FindSupportedBlockTypes(contextTypes);
            string generatedSource = BuildSource(nodeTypes, contextTypes, blockTypes);
            string generatedFilePath = GetGeneratedFilePath();

            Directory.CreateDirectory(Path.GetDirectoryName(generatedFilePath));
            WriteGitIgnore();
            List<Type> styledTypes = new List<Type>(nodeTypes);
            styledTypes.AddRange(contextTypes);
            GenerateStyles(styledTypes);

            if (File.Exists(generatedFilePath) &&
                File.ReadAllText(generatedFilePath) == generatedSource)
            {
                // The adapters on disk are the ones currently compiled, so graphs
                // can now be imported with every node type available.
                RegisterAdaptersDependency(generatedSource);
                return;
            }

            // Writing the source triggers a recompilation. The next pass (after
            // the domain reload) finds it unchanged and registers the dependency.
            File.WriteAllText(generatedFilePath, generatedSource, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(GetGeneratedFileAssetPath());
        }

        /// <summary>
        /// Every .cozygraph import depends on this value. Graph Toolkit needs the
        /// generated adapter classes to load a graph's nodes, so whenever the
        /// adapters change (including the first generation in a fresh clone, where
        /// graphs were imported before any adapter existed) Unity reimports the
        /// graphs automatically.
        /// </summary>
        private static void RegisterAdaptersDependency(string generatedSource)
        {
            Hash128 adaptersHash = Hash128.Compute(generatedSource);
            if (SessionState.GetString(AdaptersDependencySessionKey, string.Empty) == adaptersHash.ToString())
                return;

            SessionState.SetString(AdaptersDependencySessionKey, adaptersHash.ToString());
            AssetDatabase.RegisterCustomDependency(AdaptersDependencyName, adaptersHash);
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// The generated folder is rebuilt automatically, so it is kept out of Git:
        /// everything inside it is ignored except this .gitignore itself. Unity
        /// does not import dot-files, so projects without Git are unaffected.
        /// </summary>
        private static void WriteGitIgnore()
        {
            string gitIgnorePath = Path.Combine(
                Path.GetDirectoryName(Application.dataPath),
                GeneratedRootAssetPath,
                ".gitignore");
            string gitIgnoreSource =
                "# Generated by Cozy Nodes and rebuilt automatically. Do not commit.\n" +
                "*\n" +
                "!.gitignore\n";

            if (File.Exists(gitIgnorePath) && File.ReadAllText(gitIgnorePath) == gitIgnoreSource)
                return;

            Directory.CreateDirectory(Path.GetDirectoryName(gitIgnorePath));
            File.WriteAllText(gitIgnorePath, gitIgnoreSource, new UTF8Encoding(false));
        }

        /// <summary>
        /// Graph Toolkit reads a node's stylesheet from its Node attribute. For
        /// public CozyNode classes, adapters are generated after reflection has
        /// read the presentation attributes, so each styled node gets a small,
        /// owned stylesheet next to the generated adapter source.
        /// </summary>
        private static void GenerateStyles(List<Type> nodeTypes)
        {
            string styleDirectoryPath = GetGeneratedStyleDirectoryPath();
            Directory.CreateDirectory(styleDirectoryPath);

            HashSet<string> requiredStyleAssetPaths =
                new HashSet<string>(StringComparer.Ordinal);

            foreach (Type nodeType in nodeTypes)
            {
                CozyNodeDefinition definition = CozyNodeReflection.GetDefinition(nodeType);
                if (!HasPresentationStyle(definition))
                    continue;

                string styleAssetPath = GetGeneratedStyleAssetPath(nodeType);
                string styleFilePath = GetGeneratedStyleFilePath(nodeType);
                string styleSource = BuildStyleSource(definition);
                requiredStyleAssetPaths.Add(styleAssetPath);

                if (File.Exists(styleFilePath) && File.ReadAllText(styleFilePath) == styleSource)
                    continue;

                File.WriteAllText(styleFilePath, styleSource, new UTF8Encoding(false));
                AssetDatabase.ImportAsset(styleAssetPath);
            }

            // This folder is owned solely by Cozy Nodes. Removing only files with
            // the generated prefix keeps styles in step with renamed or deleted
            // node types without touching any game-authored assets.
            foreach (string styleFilePath in Directory.GetFiles(
                styleDirectoryPath,
                GeneratedStyleFilePrefix + "*.uss"))
            {
                string styleAssetPath = GetGeneratedStyleAssetPath(styleFilePath);
                if (!requiredStyleAssetPaths.Contains(styleAssetPath))
                    AssetDatabase.DeleteAsset(styleAssetPath);
            }
        }

        private static List<Type> FindSupportedNodeTypes()
        {
            return FindSupportedTypes<CozyNode>();
        }

        private static List<Type> FindSupportedContextTypes()
        {
            return FindSupportedTypes<CozyContext>();
        }

        private static List<Type> FindSupportedBlockTypes(List<Type> supportedContextTypes)
        {
            List<Type> blockTypes = new List<Type>();

            foreach (Type blockType in TypeCache.GetTypesDerivedFrom<CozyBlock>())
            {
                if (!IsSupportedAuthoredType(blockType))
                    continue;

                if (!HasSupportedContext(blockType, supportedContextTypes))
                {
                    Debug.LogWarning(
                        $"Cozy Nodes cannot add block '{blockType.FullName}' because it needs " +
                        "at least one [CozyBlockFor(typeof(YourContext))] declaration that " +
                        "references a public CozyContext.");
                    continue;
                }

                blockTypes.Add(blockType);
            }

            SortTypes(blockTypes);
            return blockTypes;
        }

        private static List<Type> FindSupportedTypes<TBaseType>()
            where TBaseType : class
        {
            List<Type> types = new List<Type>();

            foreach (Type type in TypeCache.GetTypesDerivedFrom<TBaseType>())
            {
                if (IsSupportedAuthoredType(type))
                    types.Add(type);
            }

            SortTypes(types);
            return types;
        }

        private static void SortTypes(List<Type> types)
        {
            types.Sort((firstType, secondType) => string.Compare(
                firstType.AssemblyQualifiedName,
                secondType.AssemblyQualifiedName,
                StringComparison.Ordinal));
        }

        private static bool HasSupportedContext(Type blockType, List<Type> supportedContextTypes)
        {
            foreach (CozyBlockForAttribute blockFor in
                     blockType.GetCustomAttributes(typeof(CozyBlockForAttribute), false))
            {
                if (blockFor.ContextType != null && supportedContextTypes.Contains(blockFor.ContextType))
                    return true;
            }

            return false;
        }

        private static bool IsSupportedAuthoredType(Type nodeType)
        {
            if (nodeType == null || nodeType.IsAbstract || nodeType.IsGenericTypeDefinition ||
                nodeType.ContainsGenericParameters)
            {
                return false;
            }

            // The generated source lives in the project's Editor assembly, so it
            // must be able to reference the game type directly.
            if (!nodeType.IsVisible)
            {
                Debug.LogWarning(
                    $"Cozy Nodes cannot add '{nodeType.FullName}' to its authoring " +
                    "library because the class is not public.");
                return false;
            }

            if (nodeType.GetConstructor(Type.EmptyTypes) == null)
            {
                Debug.LogWarning(
                    $"Cozy Nodes cannot add '{nodeType.FullName}' to its authoring " +
                    "library because it needs a public parameterless constructor.");
                return false;
            }

            return true;
        }

        private static string BuildSource(
            List<Type> nodeTypes,
            List<Type> contextTypes,
            List<Type> blockTypes)
        {
            StringBuilder source = new StringBuilder();
            source.AppendLine("// <auto-generated>");
            source.AppendLine("// This file is generated by Cozy Nodes. Do not edit it manually.");
            source.AppendLine("// </auto-generated>");
            source.AppendLine();
            source.AppendLine("using System;");
            source.AppendLine("using ShaderFactory.CozyNodes.Editor;");
            source.AppendLine("using Unity.GraphToolkit.Editor;");
            source.AppendLine();
            source.AppendLine("namespace " + GeneratedNamespace);
            source.AppendLine("{");

            foreach (Type contextType in contextTypes)
                AppendContextAdapter(source, contextType);

            foreach (Type blockType in blockTypes)
                AppendBlockAdapter(source, blockType, contextTypes);

            foreach (Type nodeType in nodeTypes)
                AppendAdapter(source, nodeType);

            source.AppendLine("}");
            return source.ToString();
        }

        private static void AppendAdapter(StringBuilder source, Type nodeType)
        {
            CozyNodeDefinition definition = CozyNodeReflection.GetDefinition(nodeType);
            string category = "Cozy Nodes/" +
                              (string.IsNullOrWhiteSpace(definition.Category)
                                  ? "Game Nodes"
                                  : definition.Category);
            string className = "CozyNodeAdapter_" + GetStableIdentifier(nodeType);

            source.AppendLine("    [Serializable]");
            // Generated adapters compile into the game's Editor assembly, while
            // CozyGraph lives in the package's Editor assembly. Graph Toolkit
            // requires this public attribute to include cross-assembly nodes in
            // CozyGraph's native right-click item library.
            source.AppendLine("    [UseWithGraph(typeof(CozyGraph))]");
            string iconPath = string.IsNullOrWhiteSpace(definition.IconAssetPath)
                ? "null"
                : "\"" + EscapeString(definition.IconAssetPath) + "\"";
            string nodeAttribute =
                "    [Node(\"" + EscapeString(category) + "\", " + iconPath + ", \"" +
                EscapeString(definition.Title) + "\"";

            if (HasPresentationStyle(definition))
                nodeAttribute += ", \"" + EscapeString(GetGeneratedStyleAssetPath(nodeType)) + "\"";

            source.AppendLine(nodeAttribute + ")]");
            source.AppendLine("    public sealed class " + className + " : CustomCozyNode");
            source.AppendLine("    {");
            source.AppendLine("        protected override Type GetCustomNodeType()");
            source.AppendLine("        {");
            source.AppendLine("            return typeof(" + GetSourceTypeName(nodeType) + ");");
            source.AppendLine("        }");
            source.AppendLine("    }");
            source.AppendLine();
        }

        private static void AppendContextAdapter(StringBuilder source, Type contextType)
        {
            CozyNodeDefinition definition = CozyNodeReflection.GetDefinition(contextType);
            string category = "Cozy Nodes/Contexts/" +
                              (string.IsNullOrWhiteSpace(definition.Category)
                                  ? "Game Contexts"
                                  : definition.Category);
            string className = "CozyContextAdapter_" + GetStableIdentifier(contextType);
            string iconPath = string.IsNullOrWhiteSpace(definition.IconAssetPath)
                ? "null"
                : "\"" + EscapeString(definition.IconAssetPath) + "\"";
            string nodeAttribute =
                "    [Node(\"" + EscapeString(category) + "\", " + iconPath + ", \"" +
                EscapeString(definition.Title) + "\"";

            if (HasPresentationStyle(definition))
                nodeAttribute += ", \"" + EscapeString(GetGeneratedStyleAssetPath(contextType)) + "\"";

            source.AppendLine("    [Serializable]");
            source.AppendLine("    [UseWithGraph(typeof(CozyGraph))]");
            source.AppendLine(nodeAttribute + ")]");
            source.AppendLine("    public sealed class " + className + " : CustomCozyContext");
            source.AppendLine("    {");
            source.AppendLine("        protected override Type GetCustomContextType()");
            source.AppendLine("        {");
            source.AppendLine("            return typeof(" + GetSourceTypeName(contextType) + ");");
            source.AppendLine("        }");
            source.AppendLine("    }");
            source.AppendLine();
        }

        private static void AppendBlockAdapter(
            StringBuilder source,
            Type blockType,
            List<Type> supportedContextTypes)
        {
            CozyNodeDefinition definition = CozyNodeReflection.GetDefinition(blockType);
            List<Type> allowedContextTypes = new List<Type>();
            foreach (CozyBlockForAttribute blockFor in
                     blockType.GetCustomAttributes(typeof(CozyBlockForAttribute), false))
            {
                if (blockFor.ContextType != null &&
                    supportedContextTypes.Contains(blockFor.ContextType) &&
                    !allowedContextTypes.Contains(blockFor.ContextType))
                {
                    allowedContextTypes.Add(blockFor.ContextType);
                }
            }

            string className = "CozyBlockAdapter_" + GetStableIdentifier(blockType);
            string category = string.IsNullOrWhiteSpace(definition.Category)
                ? "Blocks"
                : "Blocks/" + definition.Category;
            string iconPath = string.IsNullOrWhiteSpace(definition.IconAssetPath)
                ? "null"
                : "\"" + EscapeString(definition.IconAssetPath) + "\"";
            StringBuilder contexts = new StringBuilder();
            for (int index = 0; index < allowedContextTypes.Count; index++)
            {
                if (index > 0)
                    contexts.Append(", ");

                contexts.Append("typeof(CozyContextAdapter_");
                contexts.Append(GetStableIdentifier(allowedContextTypes[index]));
                contexts.Append(")");
            }

            source.AppendLine("    [Serializable]");
            source.AppendLine("    [UseWithContext(" + contexts + ")]");
            source.AppendLine(
                "    [Node(\"" + EscapeString(category) + "\", " + iconPath + ", \"" +
                EscapeString(definition.Title) + "\")]");
            source.AppendLine("    public sealed class " + className + " : CustomCozyBlock");
            source.AppendLine("    {");
            source.AppendLine("        protected override Type GetCustomBlockType()");
            source.AppendLine("        {");
            source.AppendLine("            return typeof(" + GetSourceTypeName(blockType) + ");");
            source.AppendLine("        }");
            source.AppendLine("    }");
            source.AppendLine();
        }

        private static string GetStableIdentifier(Type nodeType)
        {
            string typeName = nodeType.AssemblyQualifiedName;
            uint hash = 2166136261;

            for (int characterIndex = 0; characterIndex < typeName.Length; characterIndex++)
            {
                hash ^= typeName[characterIndex];
                hash *= 16777619;
            }

            return hash.ToString("X8");
        }

        private static string GetSourceTypeName(Type nodeType)
        {
            return "global::" + nodeType.FullName.Replace("+", ".");
        }

        private static string EscapeString(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string GetGeneratedFilePath()
        {
            return Path.Combine(Application.dataPath, "CozyNodes.Generated", "Editor", GeneratedFileName);
        }

        private static string GetGeneratedFileAssetPath()
        {
            return GeneratedFolderAssetPath + "/" + GeneratedFileName;
        }

        private static bool HasPresentationStyle(CozyNodeDefinition definition)
        {
            if (definition == null)
                return false;

            if (definition.HasColor || definition.HasHeaderTextColor)
                return true;

            if (definition.MinimumWidth > 0)
                return true;

            foreach (CozyPortDefinition input in definition.Inputs)
            {
                if (input.MinTextAreaWidth > 0)
                    return true;
            }

            return false;
        }

        private static string BuildStyleSource(CozyNodeDefinition definition)
        {
            int textAreaWidth = 0;
            foreach (CozyPortDefinition input in definition.Inputs)
                textAreaWidth = Math.Max(textAreaWidth, input.MinTextAreaWidth);

            StringBuilder style = new StringBuilder();
            style.AppendLine("/* This file is generated by Cozy Nodes. Do not edit it manually. */");

            if (definition.HasColor)
            {
                // These are Graph Toolkit's public node-part USS class names.
                // The color is the node's header. Keeping the port area at
                // Graph Toolkit's normal dark surface preserves contrast for
                // values, ports, and user-authored options.
                string color = "#" + ColorUtility.ToHtmlStringRGBA(definition.Color);
                style.AppendLine("#title-icon-container,");
                style.AppendLine(".ge-node-title-part");
                style.AppendLine("{");
                style.AppendLine("    background-color: " + color + ";");
                style.AppendLine("}");
                style.AppendLine();
                style.AppendLine("#title-icon-container");
                style.AppendLine("{");
                style.AppendLine("    width: 100%;");
                style.AppendLine("}");
            }

            if (definition.HasHeaderTextColor)
            {
                if (definition.HasColor)
                    style.AppendLine();

                string headerTextColor = "#" +
                    ColorUtility.ToHtmlStringRGBA(definition.HeaderTextColor);
                style.AppendLine("#title-icon-container,");
                style.AppendLine(".ge-node-title-part,");
                style.AppendLine("#title-icon-container .unity-label,");
                style.AppendLine(".ge-node-title-part .unity-label");
                style.AppendLine("{");
                style.AppendLine("    color: " + headerTextColor + ";");
                style.AppendLine("}");
            }

            if (definition.MinimumWidth > 0)
            {
                if (definition.HasColor || definition.HasHeaderTextColor)
                    style.AppendLine();

                // Keep outputs at their natural width. A node's inputs and
                // outputs are separate Graph Toolkit containers, so sizing the
                // input container gives text room without stretching outputs.
                style.AppendLine(".ge-in-out-port-container-part #inputs");
                style.AppendLine("{");
                style.AppendLine("    min-width: " + definition.MinimumWidth + "px;");
                style.AppendLine("}");

                // CozyNodeWidth means the node itself has this minimum width.
                // This also covers Options, which are not part of Graph
                // Toolkit's input-port container.
                style.AppendLine();
                style.AppendLine(".ge-node");
                style.AppendLine("{");
                style.AppendLine("    min-width: " + definition.MinimumWidth + "px;");
                style.AppendLine("}");
            }

            if (textAreaWidth > 0)
            {
                if (definition.HasColor || definition.HasHeaderTextColor ||
                    definition.MinimumWidth > 0)
                    style.AppendLine();

                // Apply the field width only inside the input section. Outputs
                // keep their compact layout even when a node has a large text
                // editor on the other side.
                style.AppendLine(
                    ".ge-in-out-port-container-part #inputs .unity-base-text-field");
                style.AppendLine("{");
                style.AppendLine("    min-width: " + textAreaWidth + "px;");
                style.AppendLine("}");
            }

            return style.ToString();
        }

        private static string GetGeneratedStyleDirectoryPath()
        {
            return Path.Combine(
                Application.dataPath,
                "CozyNodes.Generated",
                "Editor",
                GeneratedStyleFolderName);
        }

        private static string GetGeneratedStyleAssetPath(Type nodeType)
        {
            return GeneratedFolderAssetPath + "/" + GeneratedStyleFolderName + "/" +
                   GeneratedStyleFilePrefix + GetStableIdentifier(nodeType) + ".uss";
        }

        private static string GetGeneratedStyleAssetPath(string styleFilePath)
        {
            return GeneratedFolderAssetPath + "/" + GeneratedStyleFolderName + "/" +
                   Path.GetFileName(styleFilePath);
        }

        private static string GetGeneratedStyleFilePath(Type nodeType)
        {
            return Path.Combine(
                GetGeneratedStyleDirectoryPath(),
                GeneratedStyleFilePrefix + GetStableIdentifier(nodeType) + ".uss");
        }
    }

    /// <summary>
    /// Regenerates adapters when game scripts change. The generated file is
    /// ignored as a trigger because generation writes only when its contents
    /// actually changed, preventing a recompilation loop.
    /// </summary>
    internal class CozyNodeAdapterGeneratorPostprocessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (ContainsScriptChangeOutsideGeneratedFolder(importedAssets) ||
                ContainsScriptChangeOutsideGeneratedFolder(deletedAssets) ||
                ContainsScriptChangeOutsideGeneratedFolder(movedAssets) ||
                ContainsScriptChangeOutsideGeneratedFolder(movedFromAssetPaths))
            {
                CozyNodeAdapterGenerator.ScheduleGeneration();
            }
        }

        private static bool ContainsScriptChangeOutsideGeneratedFolder(string[] assetPaths)
        {
            foreach (string assetPath in assetPaths)
            {
                if (!assetPath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (CozyNodeAdapterGenerator.IsGeneratedAssetPath(assetPath))
                    continue;

                return true;
            }

            return false;
        }
    }
}
