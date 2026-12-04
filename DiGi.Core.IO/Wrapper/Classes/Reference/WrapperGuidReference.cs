using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Wrapper reference that identifies an object in wrapped JSON by its full type name and GUID.
    /// </summary>
    internal sealed class WrapperGuidReference : WrapperUniqueReference<GuidReference>
    {
        [JsonInclude, JsonPropertyName("FullTypeName")]
        private readonly string? fullTypeName;

        [JsonInclude, JsonPropertyName("Guid")]
        private readonly System.Guid guid;

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperGuidReference"/> class from a GUID reference.
        /// </summary>
        /// <param name="guidReference">The GUID reference to take the full type name and GUID from; when null, both stay unset.</param>
        public WrapperGuidReference(GuidReference? guidReference)
            : base()
        {
            if (guidReference is not null)
            {
                fullTypeName = guidReference.TypeReference?.FullTypeName;
                guid = guidReference.Guid;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperGuidReference"/> class from a full type name and GUID.
        /// </summary>
        /// <param name="fullTypeName">The full type name of the referenced object.</param>
        /// <param name="guid">The GUID of the referenced object.</param>
        public WrapperGuidReference(string? fullTypeName, System.Guid guid)
            : base()
        {
            this.fullTypeName = fullTypeName;
            this.guid = guid;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperGuidReference"/> class from a type and GUID.
        /// </summary>
        /// <param name="type">The type of the referenced object; its full type name is stored.</param>
        /// <param name="guid">The GUID of the referenced object.</param>
        public WrapperGuidReference(System.Type? type, System.Guid guid)
            : base()
        {
            fullTypeName = Core.Query.FullTypeName(type);
            this.guid = guid;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperGuidReference"/> class by copying another instance.
        /// </summary>
        /// <param name="wrapperGuidReference">The instance to copy.</param>
        public WrapperGuidReference(WrapperGuidReference? wrapperGuidReference)
            : base(wrapperGuidReference)
        {
            if (wrapperGuidReference != null)
            {
                fullTypeName = wrapperGuidReference.fullTypeName;
                guid = wrapperGuidReference.guid;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperGuidReference"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperGuidReference(JsonObject jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a new <see cref="GuidReference"/> built from the stored full type name and GUID.
        /// </summary>
        [JsonIgnore]
        public override GuidReference Reference
        {
            get
            {
                return new GuidReference(new TypeReference(fullTypeName), guid);
            }
        }

        /// <summary>
        /// Creates a copy of this wrapper GUID reference.
        /// </summary>
        /// <returns>A new <see cref="WrapperGuidReference"/> with the same full type name and GUID.</returns>
        public override ISerializableObject Clone()
        {
            return new WrapperGuidReference(this);
        }
    }
}