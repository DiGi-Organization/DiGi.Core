using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to an Enum of the specified type.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted Enum, or null if conversion failed.</param>
        /// <param name="type">The target enum type.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Enum(object @object, out Enum? result, Type type)
        {
            result = default;

            if (@object == null || type == null)
            {
                return false;
            }

            Type type_Underlying = Nullable.GetUnderlyingType(type) ?? type;
            if (!type_Underlying.IsEnum)
            {
                return false;
            }

            if (@object is Enum @enum && type_Underlying.IsAssignableFrom(@enum.GetType()))
            {
                result = @enum;
                return true;
            }

            if (@object is JsonNode jsonNode)
            {
                if (jsonNode is JsonValue jsonValue)
                {
                    if (jsonValue.TryGetValue(out long long_JsonValue))
                    {
                        return TryConvert_Enum(long_JsonValue, out result, type_Underlying);
                    }
                    if (jsonValue.TryGetValue(out int int_JsonValue))
                    {
                        return TryConvert_Enum(int_JsonValue, out result, type_Underlying);
                    }
                    if (jsonValue.TryGetValue(out string? string_JsonValue))
                    {
                        return TryGetEnum(string_JsonValue, type_Underlying, out result);
                    }
                }

                return false;
            }

            if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    if (jsonElement.GetString() is string string_ElementValue)
                    {
                        return TryGetEnum(string_ElementValue, type_Underlying, out result);
                    }
                }
                else if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetInt64(out long long_ElementValue))
                {
                    return TryConvert_Enum(long_ElementValue, out result, type_Underlying);
                }

                return false;
            }

            if (@object is string text)
            {
                return TryGetEnum(text, type_Underlying, out result);
            }

            if (IsNumeric(@object))
            {
                if (TryConvert_Long(@object, out long? long_Numeric) && long_Numeric is not null)
                {
                    return TryGetEnum(long_Numeric.Value.ToString(CultureInfo.CurrentCulture), type_Underlying, out result);
                }
            }

            return false;
        }
    }
}