using DiGi.Core.Interfaces;
using System;

namespace DiGi.Core.Classes
{
    /// <summary>
    /// A serializable object found in a JSON tree, with its location and resolved type.
    /// </summary>
    public class SerializableObjectMatch
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SerializableObjectMatch"/> class.
        /// </summary>
        /// <param name="pointer">The RFC 6901 JSON Pointer of the matched object from the root; an empty string for the root itself.</param>
        /// <param name="type">The type resolved from the object's type name.</param>
        /// <param name="serializableObject">The deserialized object.</param>
        public SerializableObjectMatch(string pointer, Type type, ISerializableObject serializableObject)
        {
            Pointer = pointer;
            Type = type;
            SerializableObject = serializableObject;
        }

        /// <summary>
        /// Gets the RFC 6901 JSON Pointer of the matched object from the root; an empty string for the root itself.
        /// </summary>
        public string Pointer { get; }

        /// <summary>
        /// Gets the type resolved from the object's type name.
        /// </summary>
        public Type Type { get; }

        /// <summary>
        /// Gets the deserialized object.
        /// </summary>
        public ISerializableObject SerializableObject { get; }
    }
}
