namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether an unescaped <see cref="Constants.Reference.Separator"/> starts at the specified index.
        /// <para>The caller is responsible for having consumed any escape sequences before this index, so the
        /// character at <paramref name="index"/> is known to be unescaped.</para>
        /// </summary>
        /// <param name="value">The string to inspect.</param>
        /// <param name="index">The index to test.</param>
        /// <returns>True if the separator starts at the specified index; otherwise, false.</returns>
        public static bool IsSeparator(this string? value, int index)
        {
            if (value == null || index < 0 || index + Constants.Reference.Separator.Length > value.Length)
            {
                return false;
            }

            for (int i = 0; i < Constants.Reference.Separator.Length; i++)
            {
                if (value[index + i] != Constants.Reference.Separator[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}