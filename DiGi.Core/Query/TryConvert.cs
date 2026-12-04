using DiGi.Core.Enums;
using DiGi.Core.Interfaces;
using System;
using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to the target type.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted object, or null if conversion failed.</param>
        /// <param name="type">The target type to convert to.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert(this object? @object, out object? result, Type? type)
        {
            result = default;

            if (type is null)
            {
                return false;
            }

            if (type == typeof(object))
            {
                result = @object;
                return true;
            }

            if (@object is null)
            {
                if (type.IsNullable())
                {
                    result = null;
                    return true;
                }

                return false;
            }

            if (@object is Type)
            {
                return false;
            }

            Type? type_Object = @object?.GetType();
            if (type_Object == type || type == null)
            {
                result = @object;
                return true;
            }

            Type type_Temp = Nullable.GetUnderlyingType(type) ?? type;
            if (type_Temp.IsAssignableFrom(@object!.GetType()))
            {
                result = @object;
                return true;
            }

            bool succeeded;

            if (type_Temp.IsEnum)
            {
                succeeded = TryConvert_Enum(@object, out Enum? @enum, type_Temp);
                result = @enum;
                return succeeded;
            }

            TypeCode typeCode = System.Type.GetTypeCode(type_Temp);

            switch (typeCode)
            {
                case TypeCode.String:
                    succeeded = TryConvert_String(@object, out string? @string);
                    result = @string;
                    return succeeded;

                case TypeCode.Int32:

                    succeeded = TryConvert_Int(@object, out int? @int);
                    result = @int;
                    return succeeded;

                case TypeCode.Int64:
                    succeeded = TryConvert_Long(@object, out long? @long);
                    result = @long;
                    return succeeded;

                case TypeCode.Boolean:
                    succeeded = TryConvert_Boolean(@object, out bool? @bool);
                    result = @bool;
                    return succeeded;

                case TypeCode.Double:
                    succeeded = TryConvert_Double(@object, out double? @double);
                    result = @double;
                    return succeeded;

                case TypeCode.Decimal:
                    succeeded = TryConvert_Decimal(@object, out decimal? @decimal);
                    result = @decimal;
                    return succeeded;

                case TypeCode.Single:
                    succeeded = TryConvert_Float(@object, out float? @float);
                    result = @float;
                    return succeeded;

                case TypeCode.UInt16:
                    succeeded = TryConvert_Ushort(@object, out ushort? @ushort);
                    result = @ushort;
                    return succeeded;

                case TypeCode.UInt32:
                    succeeded = TryConvert_Uint(@object, out uint? @uint);
                    result = @uint;
                    return succeeded;

                case TypeCode.Int16:
                    succeeded = TryConvert_Short(@object, out short? @short);
                    result = @short;
                    return succeeded;

                case TypeCode.Byte:
                    succeeded = TryConvert_Byte(@object, out byte? @byte);
                    result = @byte;
                    return succeeded;

                case TypeCode.UInt64:
                    succeeded = TryConvert_Ulong(@object, out ulong? @ulong);
                    result = @ulong;
                    return succeeded;

                case TypeCode.DateTime:
                    succeeded = TryConvert_DateTime(@object, out DateTime? @dateTime);
                    result = @dateTime;
                    return succeeded;

                case TypeCode.SByte:
                    succeeded = TryConvert_Sbyte(@object, out sbyte? @sbyte);
                    result = @sbyte;
                    return succeeded;

                case TypeCode.Char:
                    succeeded = TryConvert_Char(@object, out char? @char);
                    result = @char;
                    return succeeded;
            }

            if (type_Temp == typeof(Guid))
            {
                succeeded = TryConvert_Guid(@object, out Guid? @guid);
                result = @guid;
                return succeeded;
            }
            else if (type_Temp == typeof(System.Drawing.Color))
            {
                succeeded = TryConvert_Color(@object, out System.Drawing.Color? @color);
                result = @color;
                return succeeded;
            }
            else if (type_Temp == typeof(TimeSpan))
            {
                succeeded = TryConvert_TimeSpan(@object, out TimeSpan? @timeSpan);
                result = @timeSpan;
                return succeeded;
            }
            else if (type_Temp == typeof(DateTimeOffset))
            {
                succeeded = TryConvert_DateTimeOffset(@object, out DateTimeOffset? @dateTimeOffset);
                result = @dateTimeOffset;
                return succeeded;
            }
            else if (type_Temp.IsSubclassOf(typeof(Type)) || type_Temp == typeof(Type))
            {
                succeeded = TryConvert_Type(@object, out Type? @type_Result);
                result = @type_Result;
                return succeeded;
            }
            else if (typeof(IReference).IsAssignableFrom(type_Temp))
            {
                // Must precede the ISerializableObject branch: every serializable reference is also an
                // ISerializableObject, but a reference string is the discriminated grammar, not JSON, so it has to be
                // parsed by TryParse rather than deserialized.
                succeeded = TryConvert_Reference(@object, out IReference? reference, type_Temp);
                result = reference;
                return succeeded;
            }
            else if (typeof(ISerializableObject).IsAssignableFrom(type_Temp))
            {
                succeeded = TryConvert_SerializableObject(@object, out ISerializableObject? serializableObject, type_Temp);
                result = serializableObject;
                return succeeded;
            }
            else if (typeof(JsonObject).IsAssignableFrom(type_Temp))
            {
                succeeded = TryConvert_JsonNode(@object, out JsonNode? jsonNode);
                result = jsonNode;
                return succeeded;
            }
            else if (typeof(IEnumerable).IsAssignableFrom(type_Temp))
            {
                succeeded = TryConvert_Enumerable(@object, out IEnumerable? @enumerable, type_Temp);
                result = @enumerable;
                return succeeded;
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Attempts to convert the specified object to the target type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The target type to convert to.</typeparam>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted value, or default if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert<T>(this object? @object, out T? result)
        {
            result = default;

            if (!TryConvert(@object, out object? result_Object, typeof(T)))
            {
                return false;
            }

            if (result_Object is null)
            {
                result = default;
            }
            else
            {
                result = (T)result_Object;
            }

            return true;
        }

        /// <summary>
        /// Attempts to convert the specified object using a DataType enum to determine the target type.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted object, or null if conversion failed.</param>
        /// <param name="dataType">The DataType enum value indicating the target type.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert(this object? @object, out object? result, DataType dataType)
        {
            result = null;
            if (dataType == Enums.DataType.Undefined)
            {
                return false;
            }

            return TryConvert(@object, out result, Type(dataType));
        }

        /// <summary>
        /// Attempts to convert a <see cref="JsonElement"/> to the specified target type.
        /// </summary>
        /// <param name="jsonElement">The JsonElement to convert.</param>
        /// <param name="result">When this method returns, contains the converted object, or null if conversion failed.</param>
        /// <param name="type">The target type to convert to.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert(this JsonElement jsonElement, out object? result, Type type)
        {
            result = null;
            object? rawValue = null;

            // Use a switch on ValueKind to extract the underlying value from JsonElement
            switch (jsonElement.ValueKind)
            {
                case System.Text.Json.JsonValueKind.Null:
                    // For nullable types, null is a valid result
                    if (type.IsNullable() || !type.IsValueType)
                    {
                        result = null;
                        return true;
                    }
                    return false;

                case System.Text.Json.JsonValueKind.Object:
                    // For objects, we pass the raw JSON string to be handled by
                    // TryConvert_SerializableObject or TryConvert_JsonNode
                    rawValue = jsonElement.GetRawText();
                    break;

                case System.Text.Json.JsonValueKind.Array:
                    // A numeric scalar target cannot consume an array: fail fast here instead of
                    // dispatching into a scalar converter. Enumerable and object targets still
                    // receive the element so TryConvert_Enumerable / identity can handle it.
                    {
                        Type type_Underlying = Nullable.GetUnderlyingType(type) ?? type;
                        TypeCode typeCode = System.Type.GetTypeCode(type_Underlying);
                        if (typeCode is TypeCode.Int16 or TypeCode.Int32 or TypeCode.Int64
                            or TypeCode.UInt16 or TypeCode.UInt32 or TypeCode.UInt64
                            or TypeCode.SByte or TypeCode.Byte
                            or TypeCode.Single or TypeCode.Double or TypeCode.Decimal)
                        {
                            return false;
                        }
                    }
                    rawValue = jsonElement;
                    break;

                case System.Text.Json.JsonValueKind.String:
                    // Extract the string without quotes for further parsing
                    rawValue = jsonElement.GetString();
                    break;

                case System.Text.Json.JsonValueKind.Number:
                    // We need to be careful with numbers.
                    // We can try to extract the most precise decimal and let TryConvert handle downcasting.
                    if (jsonElement.TryGetDecimal(out decimal decimalValue))
                    {
                        rawValue = decimalValue;
                    }
                    else if (jsonElement.TryGetDouble(out double doubleValue))
                    {
                        rawValue = doubleValue;
                    }
                    break;

                case System.Text.Json.JsonValueKind.True:
                    rawValue = true;
                    break;

                case System.Text.Json.JsonValueKind.False:
                    rawValue = false;
                    break;

                case System.Text.Json.JsonValueKind.Undefined:
                default:
                    return false;
            }

            // Now delegate the actual type conversion to the main TryConvert logic
            return TryConvert(rawValue, out result, type);
        }
    }
}