using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable DateTimeOffset.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted DateTimeOffset, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_DateTimeOffset(object @object, out DateTimeOffset? result)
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

            if (@object is DateTimeOffset dateTimeOffset)
            {
                result = dateTimeOffset;
                return true;
            }

            if (@object is DateTime dateTime)
            {
                try
                {
                    if (dateTime.Kind == DateTimeKind.Unspecified)
                    {
                        result = new DateTimeOffset(dateTime, TimeSpan.Zero);
                    }
                    else
                    {
                        result = new DateTimeOffset(dateTime);
                    }
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }

            if (@object is string @string)
            {
                if (DateTimeOffset.TryParse(@string, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTimeOffset dateTimeOffset_Parsed))
                {
                    result = dateTimeOffset_Parsed;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                try
                {
                    if (@object is double @double)
                    {
                        result = new DateTimeOffset(DateTime.FromOADate(@double));
                        return true;
                    }

                    long long_Val = System.Convert.ToInt64(@object, CultureInfo.CurrentCulture);
                    if (long_Val >= -62135596800L && long_Val <= 253402300799L)
                    {
                        result = DateTimeOffset.FromUnixTimeSeconds(long_Val);
                        return true;
                    }

                    result = new DateTimeOffset(long_Val, TimeSpan.Zero);
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.String:
                        if (jsonNode is JsonValue jsonValue)
                        {
                            if (jsonValue.TryGetValue(out DateTimeOffset dateTimeOffset_Value))
                            {
                                result = dateTimeOffset_Value;
                                return true;
                            }

                            if (jsonValue.TryGetValue(out string? string_Value) && DateTimeOffset.TryParse(string_Value, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTimeOffset dateTimeOffset_Parsed))
                            {
                                result = dateTimeOffset_Parsed;
                                return true;
                            }
                        }

                        string text = jsonNode.ToString();
                        if (text.StartsWith("\"", StringComparison.Ordinal) && text.EndsWith("\"", StringComparison.Ordinal) && text.Length >= 2)
                        {
                            text = text.Substring(1, text.Length - 2);
                        }

                        if (DateTimeOffset.TryParse(text, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTimeOffset dateTimeOffset_Text))
                        {
                            result = dateTimeOffset_Text;
                            return true;
                        }
                        break;

                    case System.Text.Json.JsonValueKind.Number:
                        if (jsonNode is JsonValue jsonValue_Number && jsonValue_Number.TryGetValue(out long unixTimestamp))
                        {
                            try
                            {
                                if (unixTimestamp >= -62135596800L && unixTimestamp <= 253402300799L)
                                {
                                    result = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
                                }
                                else
                                {
                                    result = new DateTimeOffset(unixTimestamp, TimeSpan.Zero);
                                }
                                return true;
                            }
                            catch (Exception)
                            {
                                return false;
                            }
                        }
                        break;
                }

                try
                {
                    result = jsonNode.GetValue<DateTimeOffset>();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String && jsonElement.TryGetDateTimeOffset(out DateTimeOffset dateTimeOffset_Parsed))
                {
                    result = dateTimeOffset_Parsed;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetInt64(out long numberVal))
                {
                    try
                    {
                        if (numberVal >= -62135596800L && numberVal <= 253402300799L)
                        {
                            result = DateTimeOffset.FromUnixTimeSeconds(numberVal);
                        }
                        else
                        {
                            result = new DateTimeOffset(numberVal, TimeSpan.Zero);
                        }
                        return true;
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                }
            }

            return false;
        }
    }
}