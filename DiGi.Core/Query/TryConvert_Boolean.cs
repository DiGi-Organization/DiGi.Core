using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable boolean.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted bool, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Boolean(object @object, out bool? result)
        {
            result = null;

            if (@object is string @string)
            {
                if (bool.TryParse(@string, out bool @bool))
                {
                    result = @bool;
                    return true;
                }

                // Avoid ToUpper() to reduce allocations. Use OrdinalIgnoreCase.
                if (string.Equals(@string, "1", StringComparison.Ordinal) ||
                    string.Equals(@string, "YES", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(@string, "TRUE", StringComparison.OrdinalIgnoreCase))
                {
                    result = true;
                    return true;
                }

                return false;
            }

            if (IsNumeric(@object))
            {
                result = System.Convert.ToInt64(@object, CultureInfo.CurrentCulture) == 1;
                return true;
            }

            if (@object is JsonNode jsonNode)
            {
                result = jsonNode?.GetValue<bool>();
                return true;
            }

            if (@object is JsonElement jsonElement)
            {
                switch (jsonElement.ValueKind)
                {
                    case System.Text.Json.JsonValueKind.True:
                        result = true;
                        return true;

                    case System.Text.Json.JsonValueKind.False:
                        result = false;
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (jsonElement.GetString() is not string value)
                        {
                            result = false;
                            return false;
                        }
                        return TryConvert_Boolean(value, out result);

                    case System.Text.Json.JsonValueKind.Number:
                        // Handling cases where 1/0 is used for boolean in JSON
                        if (jsonElement.TryGetInt64(out long @long))
                        {
                            result = (@long == 1);
                            return true;
                        }
                        break;
                }
            }

            return false;
        }
    }
}