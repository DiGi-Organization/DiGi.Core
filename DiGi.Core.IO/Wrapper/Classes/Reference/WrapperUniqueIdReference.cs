using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Wrapper reference that identifies an object in wrapped JSON by its full type name and unique identifier.
    /// </summary>
    internal sealed class WrapperUniqueIdReference : WrapperUniqueReference<UniqueIdReference>
    {
        [JsonInclude, JsonPropertyName("FullTypeName")]
        private readonly string? fullTypeName;

        [JsonInclude, JsonPropertyName("UniqueId")]
        private readonly string? uniqueId;

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueIdReference"/> class from a unique identifier reference.
        /// </summary>
        /// <param name="uniqueIdReference">The unique identifier reference to take the full type name and unique identifier from; when null, both stay unset.</param>
        public WrapperUniqueIdReference(UniqueIdReference? uniqueIdReference)
            : base()
        {
            if (uniqueIdReference is not null)
            {
                fullTypeName = uniqueIdReference.TypeReference?.FullTypeName;
                uniqueId = uniqueIdReference.UniqueId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueIdReference"/> class by copying another instance.
        /// </summary>
        /// <param name="wrapperUniqueIdReference">The instance to copy.</param>
        public WrapperUniqueIdReference(WrapperUniqueIdReference? wrapperUniqueIdReference)
            : base(wrapperUniqueIdReference)
        {
            if (wrapperUniqueIdReference != null)
            {
                fullTypeName = wrapperUniqueIdReference.fullTypeName;
                uniqueId = wrapperUniqueIdReference.uniqueId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueIdReference"/> class from a full type name and unique identifier.
        /// </summary>
        /// <param name="fullTypeName">The full type name of the referenced object.</param>
        /// <param name="uniqueId">The unique identifier of the referenced object.</param>
        public WrapperUniqueIdReference(string? fullTypeName, string? uniqueId)
            : base()
        {
            this.fullTypeName = fullTypeName;
            this.uniqueId = uniqueId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperUniqueIdReference"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperUniqueIdReference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a new <see cref="UniqueIdReference"/> built from the stored full type name and unique identifier.
        /// </summary>
        [JsonIgnore]
        public override UniqueIdReference? Reference
        {
            get
            {
                return new UniqueIdReference(new TypeReference(fullTypeName), uniqueId);
            }
        }

        /// <summary>
        /// Creates a copy of this wrapper unique identifier reference.
        /// </summary>
        /// <returns>A new <see cref="WrapperUniqueIdReference"/> with the same full type name and unique identifier.</returns>
        public override ISerializableObject? Clone()
        {
            return new WrapperUniqueIdReference(this);
        }
    }
}