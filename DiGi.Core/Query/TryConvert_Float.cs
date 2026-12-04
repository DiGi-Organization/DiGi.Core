using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable float.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted float, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Float(object @object, out float? result)
        {
            result = null;

            if (@object is null || @object is Type)
            {
                return false;
            }

            if (@object is string @string)
            {
                if (TryParseDouble(@string, out double @double))
                {
                    result = System.Convert.ToSingle(@double);
                    return true;
                }
            }
            else if (IsNumeric(@object) && @object is not System.Type)
            {
                result = System.Convert.ToSingle(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is bool @bool)
            {
                float @float = 0;
                if (@bool)
                {
                    @float = 1;
                }

                result = @float;
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<float>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert(jsonNode.GetValue<string>(), out float @float))
                        {
                            result = @float;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetSingle(out float floatVal))
                {
                    result = floatVal;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Float(value, out result);
                }
            }

            return false;
        }
    }
}