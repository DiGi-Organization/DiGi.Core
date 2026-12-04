using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable decimal.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted decimal, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Decimal(object @object, out decimal? result)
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
                if (decimal.TryParse(@string, out decimal @decimal))
                {
                    result = @decimal;
                    return true;
                }
            }
            else if (IsNumeric(@object) && @object is not System.Type)
            {
                result = System.Convert.ToDecimal(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is bool @bool)
            {
                decimal @decimal = 0;
                if (@bool)
                {
                    @decimal = 1;
                }

                result = @decimal;
                return true;
            }
            else if (@object is int @int)
            {
                result = System.Convert.ToDecimal(@int);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<decimal>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Decimal(jsonNode.GetValue<string>(), out decimal? dec_Temp))
                        {
                            result = dec_Temp;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetDecimal(out decimal decVal))
                {
                    result = decVal;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    return TryConvert_Decimal(value, out result);
                }
            }

            return false;
        }
    }
}