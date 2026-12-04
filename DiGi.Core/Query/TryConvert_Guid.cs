using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable <see cref="Guid"/>.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted Guid, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Guid(object @object, out Guid? result)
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
                if (Guid.TryParse(@string, out Guid guid))
                {
                    result = guid;
                    return true;
                }
            }

            if (@object is JsonNode jsonNode)
            {
                if (jsonNode.GetValueKind() == System.Text.Json.JsonValueKind.String)
                {
                    if (Guid.TryParse(jsonNode.GetValue<string>(), out Guid guid))
                    {
                        result = guid;
                        return true;
                    }
                }
            }

            if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String && jsonElement.TryGetGuid(out Guid guidVal))
                {
                    result = guidVal;
                    return true;
                }
            }

            return false;
        }
    }
}