using DiGi.Core.Classes;
using System.Collections.Generic;

namespace DiGi.Core.Interfaces
{
    /// <summary>
    /// Serializable collection of objects grouped by type.
    /// </summary>
    public interface ICluster : ISerializableObject
    {
        /// <summary>
        /// Gets the type references of the object types held in the cluster.
        /// </summary>
        List<TypeReference> TypeReferences { get; }
    }

    /// <summary>
    /// Serializable collection of objects of type <typeparamref name="T"/> grouped by type.
    /// </summary>
    /// <typeparam name="T">The type of the held objects.</typeparam>
    public interface ICluster<T> : ICluster where T : ISerializableObject
    {
        /// <summary>
        /// Gets the objects held in the cluster.
        /// </summary>
        List<T> Objects { get; }
    }
}