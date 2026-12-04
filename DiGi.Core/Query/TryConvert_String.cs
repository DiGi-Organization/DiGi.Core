using DiGi.Core.Interfaces;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable string.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted string, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_String(this object? @object, out string? result)
        {
            result = null;

            if (@object is null)
            {
                return true;
            }

            if (@object is ISerializableObject serializable)
            {
                result = serializable.ToJsonObject()?.ToString();
                return true;
            }

            if (@object is JsonNode jsonNode)
            {
                if (jsonNode is JsonValue jsonValue && jsonValue.TryGetValue(out string? string_Value))
                {
                    result = string_Value;
                    return true;
                }

                result = jsonNode.ToString();
                return true;
            }

            if (@object is JsonElement jsonElement)
            {
                result = jsonElement.ValueKind == System.Text.Json.JsonValueKind.String ? jsonElement.GetString() : jsonElement.GetRawText();
                return true;
            }

            result = @object?.ToString();
            return true;
        }
    }
}