using System;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Retrieves an attribute from the Type level (e.g., for CategoryAttribute on Enum declaration).
        /// </summary>
        /// <typeparam name="TAttribute">The type of the attribute to retrieve.</typeparam>
        /// <param name="type">The type from which to retrieve the attribute.</param>
        /// <returns>The specified attribute if found; otherwise, null.</returns>
        public static TAttribute? CustomTypeAttribute<TAttribute>(Type? type) where TAttribute : Attribute
        {
            if (type is null)
            {
                return default;
            }

            return CustomAttribute<TAttribute>(type);
        }
    }
}