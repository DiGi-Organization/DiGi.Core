using DiGi.Core.Interfaces;
using DiGi.Core.IO.Wrapper.Interfaces;

namespace DiGi.Core.IO.Interfaces
{
    /// <summary>
    /// Serializable metadata object kept in the metadata storage of a wrapper, at most one per type.
    /// </summary>
    public interface IMetadata : ISerializableObject, IWrapperObject
    {
    }
}