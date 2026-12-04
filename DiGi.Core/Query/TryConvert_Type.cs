using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a <see cref="System.Type"/>.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted Type value if successful; otherwise, the default value.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Type(object @object, out Type? result)
        {
            result = default;

            if (@object is Type type_Val)
            {
                result = type_Val;
                return true;
            }

            if (@object is string @string && !string.IsNullOrWhiteSpace(@string))
            {
                result = System.Type.GetType(@string);
                return true;
            }

            if (@object is JsonNode jsonNode)
            {
                if (jsonNode.GetValueKind() == System.Text.Json.JsonValueKind.String)
                {
                    string? string_Type = jsonNode.GetValue<string>();
                    if (!string.IsNullOrWhiteSpace(string_Type))
                    {
                        result = System.Type.GetType(string_Type);
                        return true;
                    }
                }
            }

            if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    string? string_Type = jsonElement.GetString();
                    if (!string.IsNullOrWhiteSpace(string_Type))
                    {
                        result = System.Type.GetType(string_Type);
                        return true;
                    }
                }
            }

            return false;
        }
    }
}