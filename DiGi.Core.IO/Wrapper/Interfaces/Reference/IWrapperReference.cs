using DiGi.Core.Classes;
using DiGi.Core.Interfaces;

namespace DiGi.Core.IO.Wrapper.Interfaces
{
    /// <summary>
    /// Serializable reference used to replace an object in wrapped JSON.
    /// </summary>
    internal interface IWrapperReference : ISerializableReference, IWrapperObject
    {
    }

    /// <summary>
    /// Wrapper reference that wraps a <typeparamref name="TSerializableReference"/>.
    /// </summary>
    /// <typeparam name="TSerializableReference">The type of the wrapped serializable reference.</typeparam>
    internal interface IWrapperReference<TSerializableReference> where TSerializableReference : SerializableReference
    {
    }
}