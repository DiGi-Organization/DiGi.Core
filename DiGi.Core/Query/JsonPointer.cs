namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Appends one reference token to an RFC 6901 JSON Pointer, escaping '~' as "~0" and '/' as "~1".
        /// </summary>
        /// <param name="pointer">The pointer to extend; null or empty for the root.</param>
        /// <param name="token">The reference token to append (a property name, or an array index as invariant-culture text); null is treated as empty.</param>
        /// <returns>The extended JSON Pointer.</returns>
        public static string JsonPointer(string? pointer, string? token)
        {
            string token_Escaped = token == null ? string.Empty : token.Replace("~", "~0").Replace("/", "~1");

            return string.Concat(pointer ?? string.Empty, "/", token_Escaped);
        }
    }
}
