using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Wrapper reference that identifies a type in wrapped JSON by its full type name.
    /// </summary>
    internal sealed class WrapperTypeReference : WrapperReference<TypeReference>
    {
        [JsonInclude, JsonPropertyName("FullTypeName")]
        private readonly string? fullTypeName;

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperTypeReference"/> class from a type reference.
        /// </summary>
        /// <param name="typeReference">The type reference to take the full type name from; when null, the name stays unset.</param>
        public WrapperTypeReference(TypeReference? typeReference)
            : base()
        {
            if (typeReference != null)
            {
                fullTypeName = typeReference.FullTypeName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperTypeReference"/> class by copying another instance.
        /// </summary>
        /// <param name="wrapperTypeReference">The instance to copy.</param>
        public WrapperTypeReference(WrapperTypeReference? wrapperTypeReference)
            : base(wrapperTypeReference)
        {
            if (wrapperTypeReference != null)
            {
                fullTypeName = wrapperTypeReference.fullTypeName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperTypeReference"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperTypeReference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a new <see cref="TypeReference"/> built from the stored full type name.
        /// </summary>
        [JsonIgnore]
        public override TypeReference? Reference
        {
            get
            {
                return new TypeReference(fullTypeName);
            }
        }

        /// <summary>
        /// Creates a copy of this wrapper type reference.
        /// </summary>
        /// <returns>A new <see cref="WrapperTypeReference"/> with the same full type name.</returns>
        public override ISerializableObject? Clone()
        {
            return new WrapperTypeReference(this);
        }
    }
}