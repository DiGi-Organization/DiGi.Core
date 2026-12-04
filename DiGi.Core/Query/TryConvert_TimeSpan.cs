using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a <see cref="TimeSpan"/>.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted TimeSpan value if successful; otherwise, the default value.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_TimeSpan(object @object, out TimeSpan? result)
        {
            result = default;

            if (@object == null)
            {
                return false;
            }

            if (@object is TimeSpan timeSpan_Val)
            {
                result = timeSpan_Val;
                return true;
            }

            if (@object is string @string)
            {
                if (TimeSpan.TryParse(@string, out TimeSpan timeSpan))
                {
                    result = timeSpan;
                    return true;
                }
            }

            if (@object is JsonNode jsonNode)
            {
                if (jsonNode.GetValueKind() == System.Text.Json.JsonValueKind.String)
                {
                    if (TimeSpan.TryParse(jsonNode.GetValue<string>(), out TimeSpan timeSpan))
                    {
                        result = timeSpan;
                        return true;
                    }
                }
            }

            if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (TimeSpan.TryParse(jsonElement.GetString(), out TimeSpan timeSpan))
                    {
                        result = timeSpan;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}