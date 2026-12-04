using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable short.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted short, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Short(object @object, out short? result)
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
                if (short.TryParse(@string, out short @short))
                {
                    result = @short;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                result = System.Convert.ToInt16(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<short>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Short(jsonNode.GetValue<string>(), out short? @short_Temp))
                        {
                            result = @short_Temp;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetInt16(out short shortVal))
                {
                    result = shortVal;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Short(value, out result);
                }
            }

            return false;
        }
    }
}