using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable double.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted double, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Double(object @object, out double? result)
        {
            result = null;

            if (@object is null || @object is Type)
            {
                return false;
            }

            TypeCode typeCode = System.Type.GetTypeCode(@object.GetType());

            switch (typeCode)
            {
                case TypeCode.String:
                    if (TryParseDouble((string)@object, out double @double))
                    {
                        result = @double;
                        return true;
                    }
                    break;

                case TypeCode.Boolean:
                    result = (bool)@object ? 1 : 0;
                    return true;
            }

            if (IsNumeric(@object) && @object is not System.Type)
            {
                result = System.Convert.ToDouble(@object, CultureInfo.CurrentCulture);
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.Number:
                        result = jsonNode.GetValue<double>();
                        return true;

                    case System.Text.Json.JsonValueKind.String:
                        if (TryConvert_Double(jsonNode.GetValue<string>(), out double? @double))
                        {
                            result = @double;
                            return true;
                        }
                        break;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetDouble(out double doubleVal))
                {
                    result = doubleVal;
                    return true;
                }

                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is not string value)
                    {
                        return false;
                    }

                    if (TryConvert_Double(value, out double? stringDouble))
                    {
                        result = stringDouble;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}