using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable char.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted char value if successful; otherwise, null.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Char(object @object, out char? result)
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

            if (@object is char ch)
            {
                result = ch;
                return true;
            }

            if (@object is string @string)
            {
                if (char.TryParse(@string, out char ch_Val))
                {
                    result = ch_Val;
                    return true;
                }
            }
            else if (@object is JsonNode jsonNode)
            {
                if (jsonNode.GetValueKind() == System.Text.Json.JsonValueKind.String)
                {
                    if (char.TryParse(jsonNode.GetValue<string>(), out char ch_Val))
                    {
                        result = ch_Val;
                        return true;
                    }
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (char.TryParse(jsonElement.GetString(), out char ch_Val))
                    {
                        result = ch_Val;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}