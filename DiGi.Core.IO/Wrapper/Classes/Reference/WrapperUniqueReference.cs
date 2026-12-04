using DiGi.Core.Classes;
using DiGi.Core.IO.Wrapper.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Base class for wrapper references that wrap a <typeparamref name="TUniqueReference"/> identifying a single object.
    /// </summary>
    /// <typeparam name="TUniqueReference">The type of the wrapped unique reference.</typeparam>
    internal abstract class WrapperUniqueReference<TUniqueReference> : WrapperReference<TUniqueReference>, IWrapperUniqueReference<TUniqueReference> where TUniqueReference : UniqueReference
    {
        [JsonIgnore]
        private WrapperTypeReference? wrapperTypeReference;

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueReference{TUniqueReference}"/> class.
        /// </summary>
        public WrapperUniqueReference()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueReference{TUniqueReference}"/> class by copying another instance.
        /// </summary>
        /// <param name="wrapperUniqueReference">The instance to copy.</param>
        public WrapperUniqueReference(WrapperUniqueReference<TUniqueReference>? wrapperUniqueReference)
            : base(wrapperUniqueReference)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueReference{TUniqueReference}"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperUniqueReference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the wrapper type reference built from the type reference of the wrapped reference; created on first access and cached.
        /// </summary>
        [JsonIgnore]
        public WrapperTypeReference? WrapperTypeReference
        {
            get
            {
                if (wrapperTypeReference == null)
                {
                    wrapperTypeReference = new WrapperTypeReference(Reference?.TypeReference);
                }

                return wrapperTypeReference;
            }
        }
    }
}