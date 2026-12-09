using System;
using System.Collections.Generic;

namespace ShaderFactory.CozyNodes.Runtime
{
    /// <summary>
    /// Unity-serializable representation of a Cozy value. Arrays hold scalar
    /// elements, matching Cozy Nodes' deliberate one-dimensional-array limit.
    /// </summary>
    [Serializable]
    internal sealed class CozySerializedValue : CozySerializedScalarValue
    {
        public List<CozySerializedScalarValue> ArrayElements = new();

        public void SetValue(object value, Type declaredType = null)
        {
            CozyValueTypeRegistry.Write(this, value, declaredType);
        }

        public object GetValue(Type valueType)
        {
            return CozyValueTypeRegistry.Read(this, valueType);
        }

        internal void Clear()
        {
            ClearScalarValues();
            ArrayElements.Clear();
        }
    }

    /// <summary>
    /// A non-recursive element stored inside a serialized Cozy array. Keeping
    /// this separate from <see cref="CozySerializedValue"/> prevents Unity from
    /// treating the supported one-dimensional arrays as an arbitrary object graph.
    /// </summary>
    [Serializable]
    internal class CozySerializedScalarValue
    {
        public string StringValue;
        public float FloatValue;
        public int IntValue;
        public bool BoolValue;
        public UnityEngine.Vector3 Vector3Value;

        /// <summary>
        /// Unity object values such as GameObject and Transform. A graph asset
        /// can only hold project assets here (for example a prefab); a scene
        /// object can be stored only by a scene component such as CozyManager.
        /// </summary>
        public UnityEngine.Object ObjectValue;

        internal void ClearScalarValues()
        {
            StringValue = null;
            FloatValue = 0f;
            IntValue = 0;
            BoolValue = false;
            Vector3Value = UnityEngine.Vector3.zero;
            ObjectValue = null;
        }
    }
}
