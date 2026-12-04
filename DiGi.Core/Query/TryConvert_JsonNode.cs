using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to a <see cref="JsonNode"/>.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted JsonNode, or null if conversion failed.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_JsonNode(object @object, out JsonNode? result)
        {
            result = default;

            if (@object is string @string)
            {
                try
                {
                    result = JsonNode.Parse(@string);
                    return true;
                }
                catch (JsonException)
                {
                    return false;
                }
            }

            return false;
        }
    }
}