using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Threading;

namespace DiGi.Core
{
    public static partial class Create
    {
        /// <summary>
        /// Finds serializable objects anywhere in a JSON tree, in document order. A JSON object whose type name resolves to a
        /// type accepted by <paramref name="func"/> is deserialized and its children are not walked; every other object and
        /// array is walked. The walk is iterative, so deeply nested input cannot overflow the call stack. Type names are
        /// resolved with <see cref="Query.Type(string?, bool)"/>, which finds types in loaded assemblies only: callers must
        /// load the assemblies of the types they expect before calling this method.
        /// </summary>
        /// <param name="jsonNode">The root of the JSON tree.</param>
        /// <param name="func">Decides whether objects of a resolved type are matched; null matches every type implementing <see cref="ISerializableObject"/>.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>The matches with their RFC 6901 JSON Pointers, an empty list when nothing matched, or null when <paramref name="jsonNode"/> is null.</returns>
        public static List<SerializableObjectMatch>? SerializableObjectMatches(this JsonNode? jsonNode, Func<Type, bool>? func, CancellationToken cancellationToken = default)
        {
            if (jsonNode == null)
            {
                return null;
            }

            List<SerializableObjectMatch> result = [];

            Dictionary<string, Type?> types = [];

            Stack<KeyValuePair<string, JsonNode>> stack = new();
            stack.Push(new KeyValuePair<string, JsonNode>(string.Empty, jsonNode));

            cancellationToken.ThrowIfCancellationRequested();

            int count = 0;
            while (stack.Count > 0)
            {
                count++;
                if (count % 1000 == 0)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                }

                KeyValuePair<string, JsonNode> keyValuePair = stack.Pop();
                string pointer = keyValuePair.Key;
                JsonNode jsonNode_Current = keyValuePair.Value;

                if (jsonNode_Current is JsonArray jsonArray)
                {
                    for (int i = jsonArray.Count - 1; i >= 0; i--)
                    {
                        JsonNode? jsonNode_Child = jsonArray[i];
                        if (jsonNode_Child == null)
                        {
                            continue;
                        }

                        stack.Push(new KeyValuePair<string, JsonNode>(Query.JsonPointer(pointer, i.ToString(CultureInfo.InvariantCulture)), jsonNode_Child));
                    }

                    continue;
                }

                if (jsonNode_Current is not JsonObject jsonObject)
                {
                    continue;
                }

                string? fullTypeName = Query.FullTypeName(jsonObject);
                if (!string.IsNullOrWhiteSpace(fullTypeName))
                {
                    if (!types.TryGetValue(fullTypeName!, out Type? type))
                    {
                        type = Query.Type(fullTypeName);
                        types[fullTypeName!] = type;
                    }

                    if (type != null && typeof(ISerializableObject).IsAssignableFrom(type) && (func == null || func.Invoke(type)))
                    {
                        ISerializableObject? serializableObject = SerializableObject<ISerializableObject>(jsonObject);
                        if (serializableObject != null)
                        {
                            result.Add(new SerializableObjectMatch(pointer, type, serializableObject));
                            continue;
                        }
                    }
                }

                List<KeyValuePair<string, JsonNode>> children = [];
                foreach (KeyValuePair<string, JsonNode?> keyValuePair_Child in jsonObject)
                {
                    if (keyValuePair_Child.Value == null)
                    {
                        continue;
                    }

                    children.Add(new KeyValuePair<string, JsonNode>(Query.JsonPointer(pointer, keyValuePair_Child.Key), keyValuePair_Child.Value));
                }

                for (int i = children.Count - 1; i >= 0; i--)
                {
                    stack.Push(children[i]);
                }
            }

            return result;
        }
    }
}
