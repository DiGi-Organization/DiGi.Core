using DiGi.Core.Classes;
using DiGi.Core.IO.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Metadata stored by a <see cref="Wrapper"/> that records the text of the wrapper unique reference of each top-level object added to it.
    /// </summary>
    internal sealed class WrapperMetadata : SerializableObject, IMetadata
    {
        [JsonInclude, JsonPropertyName(nameof(References))]
        private readonly List<string> references = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperMetadata"/> class with no references.
        /// </summary>
        public WrapperMetadata()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperMetadata"/> class by copying the references of another instance.
        /// </summary>
        /// <param name="wrapperMetadata">The instance to copy.</param>
        public WrapperMetadata(WrapperMetadata? wrapperMetadata)
            : base(wrapperMetadata)
        {
            if (wrapperMetadata != null)
            {
                if (wrapperMetadata.references != null)
                {
                    references.AddRange(wrapperMetadata.references);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperMetadata"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperMetadata(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the live list of wrapper unique reference texts of the top-level objects added to the wrapper; changes to it change this metadata.
        /// </summary>
        [JsonIgnore]
        public List<string> References
        {
            get
            {
                return references;
            }
        }
    }
}