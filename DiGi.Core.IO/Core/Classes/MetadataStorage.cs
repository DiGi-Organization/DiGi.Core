using DiGi.Core.Classes;
using DiGi.Core.IO.Interfaces;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Classes
{
    /// <summary>
    /// Serializable container, stored under a fixed GUID, that holds at most one <see cref="IMetadata"/> object per metadata type.
    /// </summary>
    internal sealed class MetadataStorage : GuidObject, IEnumerable<IMetadata>, IIOObject
    {
        [JsonIgnore]
        private readonly Dictionary<TypeReference, IMetadata> dictionary = [];

        /// <summary>
        /// Initializes a new, empty instance of the <see cref="MetadataStorage"/> class with the fixed metadata storage GUID.
        /// </summary>
        public MetadataStorage()
            : base(Constants.MetadataStorage.Guid)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataStorage"/> class with the fixed metadata storage GUID, holding the same metadata objects as another instance (not cloned).
        /// </summary>
        /// <param name="metadataStorage">The instance to copy the metadata from.</param>
        public MetadataStorage(MetadataStorage? metadataStorage)
            : base(Constants.MetadataStorage.Guid, metadataStorage)
        {
            if (metadataStorage != null)
            {
                Metadatas = metadataStorage.Metadatas;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataStorage"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public MetadataStorage(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets or sets the stored metadata objects.
        /// <para>Getting returns a new array; setting replaces all stored metadata, keeping the last object of each type and skipping null entries.</para>
        /// </summary>
        [JsonInclude, JsonPropertyName("Metadatas")]
        public IEnumerable<IMetadata> Metadatas
        {
            get
            {
                return [.. dictionary.Values];
            }

            set
            {
                dictionary.Clear();
                if (value == null)
                {
                    return;
                }

                foreach (IMetadata metadata in value)
                {
                    System.Type? type = metadata?.GetType();
                    if (type == null)
                    {
                        continue;
                    }

                    dictionary[type!] = metadata!;
                }
            }
        }

        /// <summary>
        /// Returns an enumerator over a snapshot of the stored metadata objects.
        /// </summary>
        /// <returns>An enumerator over the stored metadata objects.</returns>
        public IEnumerator<IMetadata> GetEnumerator()
        {
            return Metadatas?.GetEnumerator() ?? Enumerable.Empty<IMetadata>().GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Gets the stored metadata object whose type is exactly <typeparamref name="TMetadata"/>.
        /// </summary>
        /// <typeparam name="TMetadata">The metadata type to look up.</typeparam>
        /// <returns>The stored metadata object, or the default value when none of that exact type is stored.</returns>
        public TMetadata? GetMetadata<TMetadata>() where TMetadata : IMetadata
        {
            if (!dictionary.TryGetValue(new TypeReference(typeof(TMetadata)), out IMetadata metadata) || metadata == null)
            {
                return default;
            }

            if (metadata is not TMetadata)
            {
                return default;
            }

            return (TMetadata)metadata;
        }

        /// <summary>
        /// Stores the specified metadata object, replacing any stored object of the same type; does nothing when <paramref name="metadata"/> is null.
        /// </summary>
        /// <param name="metadata">The metadata object to store.</param>
        public void SetMetadata(IMetadata? metadata)
        {
            if (metadata == null)
            {
                return;
            }

            dictionary[new TypeReference(metadata.GetType())] = metadata;
        }
    }
}