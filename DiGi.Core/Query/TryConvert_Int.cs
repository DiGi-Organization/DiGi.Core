using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable int.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted int, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Int(object @object, out int? result)
        {
            result = null;

            if (@object is string s && int.TryParse(s, out int i))
            {
                result = i;
                return true;
            }

            if (@object is Enum @enum)
            {
                result = System.Convert.ToInt32(@enum, CultureInfo.CurrentCulture);
                return true;
            }

            if (IsNumeric(@object))
            {
                result = System.Convert.ToInt32(@object, CultureInfo.CurrentCulture);
                return true;
            }

            if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<int>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Int(jsonNode.GetValue<string>(), out int? @int))
                        {
                            result = @int;
                            return true;
                        }
                        break;
                }
            }

            // Added: Support for JsonElement
            if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetInt32(out int intVal))
                {
                    result = intVal;
                    return true;
                }

                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    if (TryConvert_Int(value, out int? stringInt))
                    {
                        result = stringInt;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}