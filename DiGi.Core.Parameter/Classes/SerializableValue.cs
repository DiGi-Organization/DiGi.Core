namespace DiGi.Core.Parameter.Classes
{
    /// <summary>
    /// Immutable holder of a value that can be serialized; currently created only from a <see cref="string"/>.
    /// </summary>
    public readonly struct SerializableValue
    {
        private readonly object? value;

        private SerializableValue(object? value)
        {
            this.value = value;
        }

        /// <summary>
        /// Converts a string to a <see cref="SerializableValue"/> holding it.
        /// </summary>
        /// <param name="value">The string to hold; a null string still yields a non-null <see cref="SerializableValue"/> holding null.</param>
        /// <returns>A <see cref="SerializableValue"/> holding <paramref name="value"/>.</returns>
        public static implicit operator SerializableValue?(string? value)
        {
            return new SerializableValue(value);
        }

        /// <summary>
        /// Converts a <see cref="SerializableValue"/> to the string it holds.
        /// </summary>
        /// <param name="serializableValue">The value to convert.</param>
        /// <returns>The held string, or null when <paramref name="serializableValue"/> is null or does not hold a string.</returns>
        public static implicit operator string?(SerializableValue? serializableValue)
        {
            if (serializableValue == null)
            {
                return null;
            }

            return serializableValue.Value.value as string;
        }

        /// <summary>
        /// Determines whether two <see cref="SerializableValue"/> instances are not equal, comparing the held objects by reference.
        /// </summary>
        /// <param name="serializableValue_1">The first value to compare.</param>
        /// <param name="serializableValue_2">The second value to compare.</param>
        /// <returns>true if exactly one is null or the held objects are different instances; otherwise, false.</returns>
        public static bool operator !=(SerializableValue? serializableValue_1, SerializableValue? serializableValue_2)
        {
            if (serializableValue_1 is null && serializableValue_2 is null)
            {
                return false;
            }

            if (serializableValue_1 is null || serializableValue_2 is null)
            {
                return true;
            }

            return serializableValue_1.Value.value != serializableValue_2.Value.value;
        }

        /// <summary>
        /// Determines whether two <see cref="SerializableValue"/> instances are equal, comparing the held objects by reference.
        /// </summary>
        /// <param name="serializableValue_1">The first value to compare.</param>
        /// <param name="serializableValue_2">The second value to compare.</param>
        /// <returns>true if both are null or the held objects are the same instance (or both null); otherwise, false.</returns>
        public static bool operator ==(SerializableValue? serializableValue_1, SerializableValue? serializableValue_2)
        {
            if (serializableValue_1 is null && serializableValue_2 is null)
            {
                return true;
            }

            if (serializableValue_1 is null || serializableValue_2 is null)
            {
                return false;
            }

            return serializableValue_1.Value.value == serializableValue_2.Value.value;
        }

        /// <summary>
        /// Determines whether the specified object is a <see cref="SerializableValue"/> whose held object has the same hash code.
        /// </summary>
        /// <param name="obj">The object to compare with this value.</param>
        /// <returns>true if <paramref name="obj"/> is a <see cref="SerializableValue"/> with an equal hash code; otherwise, false.</returns>
        public override readonly bool Equals(object? obj)
        {
            if (obj is SerializableValue serializableValue)
            {
                return serializableValue.GetHashCode() == GetHashCode();
            }

            return false;
        }

        /// <summary>
        /// Returns the hash code of the held object.
        /// </summary>
        /// <returns>The hash code of the held object, or -1 when it is null.</returns>
        public override readonly int GetHashCode()
        {
            return value?.GetHashCode() ?? -1;
        }
    }
}