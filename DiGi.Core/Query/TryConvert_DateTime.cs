using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a nullable <see cref="DateTime"/>.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted DateTime, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_DateTime(object @object, out DateTime? result)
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
                result = dateTimeOffset.DateTime;
                return true;
            }

            if (@object is string @string)
            {
                if (DateTime.TryParse(@string, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime dateTime))
                {
                    result = dateTime;
                    return true;
                }
            }
            else if (IsNumeric(@object))
            {
                result = @object is double @double ? DateTime.FromOADate(@double) : new DateTime(System.Convert.ToInt64(@object, CultureInfo.CurrentCulture));
                return true;
            }
            else if (@object is JsonNode jsonNode)
            {
                switch (jsonNode.GetValueKind())
                {
                    case System.Text.Json.JsonValueKind.String:
                        // Using ToString() is safer as it provides the string representation
                        // without the strict type-checking constraints of GetValue<string>()
                        string text = jsonNode.ToString();
                        if (text.StartsWith("\"", StringComparison.Ordinal) && text.EndsWith("\"", StringComparison.Ordinal))
                        {
                            text = text.Substring(1, text.Length - 2);
                        }

                        // We don't need Substring here; System.Text.Json.Nodes handles
                        // JSON quotes automatically during the ToString/GetValue call
                        // string text = jsonNode.GetValue<string>();
                        if (DateTime.TryParse(text, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime dateTime))
                        {
                            result = dateTime;
                            return true;
                        }
                        break;

                    case System.Text.Json.JsonValueKind.Number:
                        // Optional: Handle Unix timestamps if your database or API sends them as numbers
                        if (jsonNode.AsValue().TryGetValue(out long unixTimestamp))
                        {
                            result = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).DateTime;
                            return true;
                        }
                        break;
                }

                try
                {
                    // Final fallback attempt for standard ISO 8601 formats
                    result = jsonNode.GetValue<DateTime>();
                    return true;
                }
                catch (Exception)
                {
                    // Return default value if all conversion attempts fail
                    return false;
                }
            }
            else if (@object is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.String && jsonElement.TryGetDateTime(out DateTime dt))
                {
                    result = dt;
                    return true;
                }
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Number && jsonElement.TryGetInt64(out long ticks))
                {
                    // Handling ticks or Unix timestamps via the numeric path
                    result = new DateTime(ticks);
                    return true;
                }
            }

            return false;
        }
    }
}