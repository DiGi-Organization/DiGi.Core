using DiGi.Core.Interfaces;

namespace DiGi.Core.IO.Interfaces
{
    /// <summary>
    /// Serializable object that carries a serialized payload as raw bytes.
    /// </summary>
    public interface IArchive : ISerializableObject, IIOObject
    {
        /// <summary>
        /// Gets the raw bytes of the archived payload, or null when it holds none.
        /// </summary>
        byte[]? Bytes { get; }
    }
}