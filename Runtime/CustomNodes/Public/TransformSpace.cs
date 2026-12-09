namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Chooses whether a Transform node works in world space or relative to the
    /// Transform's parent (local space).
    /// </summary>
    public enum TransformSpace
    {
        World,
        Local
    }
}
