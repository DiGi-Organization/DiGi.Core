using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using DiGi.Core.IO.Wrapper.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Base class for serializable references used to replace objects in wrapped JSON, compared by their text representation.
    /// </summary>
    internal abstract class WrapperReference : SerializableObject, IWrapperReference
    {
        [JsonIgnore]
        private int? hashCode;

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperReference"/> class.
        /// </summary>
        public WrapperReference()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperReference"/> class by copying another instance.
        /// </summary>
        /// <param name="wrapperReference">The instance to copy.</param>
        public WrapperReference(WrapperReference? wrapperReference)
            : base(wrapperReference)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperReference"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperReference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Determines whether two <see cref="WrapperReference"/> instances are not equal; the negation of <c>==</c>.
        /// </summary>
        /// <param name="wrapperReference_1">The first instance to compare.</param>
        /// <param name="wrapperReference_2">The second instance to compare.</param>
        /// <returns>true if exactly one operand is null, or both are non-null and not equal; otherwise, false.</returns>
        public static bool operator !=(WrapperReference? wrapperReference_1, WrapperReference? wrapperReference_2)
        {
            return !(wrapperReference_1 == wrapperReference_2);
        }

        /// <summary>
        /// Determines whether two <see cref="WrapperReference"/> instances are equal by their text representation.
        /// </summary>
        /// <param name="wrapperReference_1">The first instance to compare.</param>
        /// <param name="wrapperReference_2">The second instance to compare.</param>
        /// <returns>true if both are the same instance, both are null, or both are non-null and equal; otherwise, false.</returns>
        public static bool operator ==(WrapperReference? wrapperReference_1, WrapperReference? wrapperReference_2)
        {
            if (Equals(wrapperReference_1, wrapperReference_2))
            {
                return true;
            }

            if (Equals(wrapperReference_1, null))
            {
                return false;
            }

            if (Equals(wrapperReference_2, null))
            {
                return false;
            }

            return wrapperReference_1.Equals(wrapperReference_2);
        }

        /// <summary>
        /// Returns a hash code computed from <see cref="object.ToString"/> on first call and cached for later calls.
        /// </summary>
        /// <returns>The hash code of the text representation.</returns>
        public override int GetHashCode()
        {
            if (hashCode == null || !hashCode.HasValue)
            {
                hashCode = ToString().GetHashCode();
            }

            return hashCode.Value;
        }

        /// <summary>
        /// Determines whether the specified object is an <see cref="IReference"/> with the same hash code.
        /// </summary>
        /// <param name="object">The object to compare with this reference.</param>
        /// <returns>true if <paramref name="object"/> is an <see cref="IReference"/> with an equal hash code; otherwise, false.</returns>
        public override bool Equals(object? @object)
        {
            if (@object == null)
            {
                return false;
            }

            if (@object is IReference reference)
            {
                return Equals(reference);
            }

            return false;
        }

        /// <summary>
        /// Determines whether the specified reference has the same hash code as this reference.
        /// </summary>
        /// <param name="reference">The reference to compare with this reference.</param>
        /// <returns>true if <paramref name="reference"/> is not null and its hash code equals this reference's; otherwise, false.</returns>
        public bool Equals(IReference? reference)
        {
            if (reference == null)
            {
                return false;
            }

            return reference.GetHashCode() == GetHashCode();
        }
    }

    /// <summary>
    /// Base class for wrapper references that wrap a <typeparamref name="TSerializableReference"/>.
    /// </summary>
    /// <typeparam name="TSerializableReference">The type of the wrapped serializable reference.</typeparam>
    internal abstract class WrapperReference<TSerializableReference> : WrapperReference, IWrapperReference<TSerializableReference> where TSerializableReference : SerializableReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperReference{TSerializableReference}"/> class.
        /// </summary>
        public WrapperReference()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperReference{TSerializableReference}"/> class by copying another instance.
        /// </summary>
        /// <param name="wrapperReference">The instance to copy.</param>
        public WrapperReference(WrapperReference<TSerializableReference>? wrapperReference)
            : base(wrapperReference)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperReference{TSerializableReference}"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public WrapperReference(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the wrapped serializable reference.
        /// </summary>
        [JsonIgnore]
        public abstract TSerializableReference? Reference { get; }

        /// <summary>
        /// Returns the text representation of the wrapped reference.
        /// </summary>
        /// <returns>The text of <see cref="Reference"/>, or null when it is null.</returns>
        public override string? ToString()
        {
            return Reference?.ToString();
        }
    }
}