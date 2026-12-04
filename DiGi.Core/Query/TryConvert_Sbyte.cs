using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable sbyte.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted sbyte value if successful; otherwise, null.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Sbyte(object @object, out sbyte? result)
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
                if (sbyte.TryParse(@string, out sbyte sby))
                {
                    result = sby;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                result = System.Convert.ToSByte(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<sbyte>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Sbyte(jsonNode.GetValue<string>(), out sbyte? sby_Temp))
                        {
                            result = sby_Temp;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetSByte(out sbyte sbyVal))
                {
                    result = sbyVal;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Sbyte(value, out result);
                }
            }

            return false;
        }
    }
}