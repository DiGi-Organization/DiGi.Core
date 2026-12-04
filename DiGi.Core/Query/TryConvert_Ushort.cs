using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to an unsigned short (ushort).
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted ushort value if successful; otherwise, the default value.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Ushort(object @object, out ushort? result)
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
                if (ushort.TryParse(@string, out ushort @ushort))
                {
                    result = @ushort;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                result = System.Convert.ToUInt16(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<ushort>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Ushort(jsonNode.GetValue<string>(), out ushort? @ushort))
                        {
                            result = @ushort;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetUInt16(out ushort @ushort))
                {
                    result = @ushort;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Ushort(value, out result);
                }
            }

            return false;
        }
    }
}