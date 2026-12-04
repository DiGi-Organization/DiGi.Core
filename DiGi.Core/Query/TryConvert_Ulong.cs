using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to an unsigned long (ulong).
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted ulong value if successful; otherwise, the default value.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Ulong(object @object, out ulong? result)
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
                if (ulong.TryParse(@string, out ulong @ulong))
                {
                    result = @ulong;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                result = System.Convert.ToUInt64(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is Enum)
            {
                result = (ulong)@object;
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<ulong>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert(jsonNode.GetValue<string>(), out ulong @ulong))
                        {
                            result = @ulong;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetUInt64(out ulong ulongVal))
                {
                    result = ulongVal;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Ulong(value, out result);
                }
            }

            return false;
        }
    }
}