using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable long.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted long, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Long(object @object, out long? result)
        {
            result = null;

            if (@object is string @string && long.TryParse(@string, out long @long))
            {
                result = @long;
                return true;
            }
            else if (@object is Enum @enum)
            {
                result = System.Convert.ToInt64(@enum, CultureInfo.CurrentCulture);
                return true;
            }
            else if (IsNumeric(@object))
            {
                result = System.Convert.ToInt64(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<long>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Long(jsonNode.GetValue<string>(), out long? @long_Temp))
                        {
                            result = @long_Temp;
                            return true;
                        }
                        break;
                }
            }

            // Added: Support for JsonElement
            if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetInt64(out long longVal))
                {
                    result = longVal;
                    return true;
                }

                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    if (TryConvert_Long(value, out long? stringLong))
                    {
                        result = stringLong;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}