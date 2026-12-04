using DiGi.Core.Classes;
using DiGi.Core.IO.Wrapper.Classes;

namespace DiGi.Core.IO.Wrapper.Interfaces
{
    /// <summary>
    /// Wrapper reference that identifies a single object in wrapped JSON.
    /// </summary>
    internal interface IWrapperUniqueReference : IWrapperReference
    {
        /// <summary>
        /// Gets the wrapper type reference of the referenced object's type.
        /// </summary>
        public WrapperTypeReference? WrapperTypeReference { get; }
    }

    /// <summary>
    /// Wrapper unique reference that wraps a <typeparamref name="TUniqueReference"/>.
    /// </summary>
    /// <typeparam name="TUniqueReference">The type of the wrapped unique reference.</typeparam>
    internal interface IWrapperUniqueReference<TUniqueReference> : IWrapperUniqueReference, IWrapperReference<TUniqueReference> where TUniqueReference : UniqueReference
    {
    }
}