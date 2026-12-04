using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to an unsigned integer (uint).
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted uint value if successful; otherwise, the default value.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Uint(object @object, out uint? result)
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
                if (uint.TryParse(@string, out uint @uint))
                {
                    result = @uint;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                result = System.Convert.ToUInt32(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is Classes.Color color)
            {
                result = System.Convert.ToUInt32(color.Value);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<uint>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Uint(jsonNode.GetValue<string>(), out uint? @uint))
                        {
                            result = @uint;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetUInt32(out uint uintVal))
                {
                    result = uintVal;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Uint(value, out result);
                }
            }

            return false;
        }
    }
}