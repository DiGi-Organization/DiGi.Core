using System;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable <see cref="System.Drawing.Color"/>.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted Color, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Color(object @object, out System.Drawing.Color? result)
        {
            result = null;

            if (@object == null)
            {
                return false;
            }

            if (@object is Type)
            {
                return false;
            }

            if (@object is string @string)
            {
                if (@string.StartsWith("##", StringComparison.Ordinal))
                {
                    result = Convert.ToDrawing(@string);
                    if (!result.Equals(System.Drawing.Color.Empty))
                    {
                        return true;
                    }
                }

                if (int.TryParse(@string, out int @int))
                {
                    result = Convert.ToDrawing(@int);
                    return true;
                }

                if (uint.TryParse(@string, out uint @uint))
                {
                    result = Convert.ToDrawing(@uint);
                    return true;
                }

                result = Convert.ToDrawing(@string);
                if (!result.Equals(System.Drawing.Color.Empty))
                {
                    return true;
                }
            }
            else if (@object is Classes.Color color)
            {
                result = (System.Drawing.Color)color;
                return true;
            }
            else if (@object is int @int)
            {
                result = Convert.ToDrawing(@int);
                return true;
            }
            else if (@object is uint unit)
            {
                result = Convert.ToDrawing(unit);
                return true;
            }

            return false;
        }
    }
}