using DiGi.Core.Classes;
using DiGi.Core.IO.Wrapper.Enums;
using DiGi.Core.IO.Wrapper.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// JSON node held by a <see cref="WrapperNodeCluster"/> together with the wrapper unique reference that identifies it.
    /// <para>A wrapped node has its nested referenceable objects replaced by wrapper unique reference objects; an unwrapped node holds them in full.</para>
    /// </summary>
    internal sealed class WrapperNode : IWrapperObject
    {
        private readonly IWrapperUniqueReference? wrapperUniqueReference;
        private JsonNode? jsonNode;

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperNode"/> class from a JSON object and its wrapper unique reference.
        /// </summary>
        /// <param name="wrapperUniqueReference">The wrapper unique reference identifying the node.</param>
        /// <param name="jsonObject">The JSON object to hold; stored without cloning.</param>
        public WrapperNode(IWrapperUniqueReference? wrapperUniqueReference, JsonObject? jsonObject)
        {
            this.wrapperUniqueReference = wrapperUniqueReference;
            jsonNode = jsonObject;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperNode"/> class from a JSON array and its wrapper unique identifier reference.
        /// </summary>
        /// <param name="wrapperUniqueIdReference">The wrapper unique identifier reference identifying the node.</param>
        /// <param name="jsonArray">The JSON array to hold; stored without cloning.</param>
        public WrapperNode(WrapperUniqueIdReference? wrapperUniqueIdReference, JsonArray? jsonArray)
        {
            wrapperUniqueReference = wrapperUniqueIdReference;
            jsonNode = jsonArray;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperNode"/> class from a JSON value and its wrapper unique identifier reference.
        /// </summary>
        /// <param name="wrapperUniqueIdReference">The wrapper unique identifier reference identifying the node.</param>
        /// <param name="jsonValue">The JSON value to hold; stored without cloning.</param>
        public WrapperNode(WrapperUniqueIdReference? wrapperUniqueIdReference, JsonValue? jsonValue)
        {
            wrapperUniqueReference = wrapperUniqueIdReference;
            jsonNode = jsonValue;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperNode"/> class from a JSON node, deriving the wrapper unique reference from the node itself.
        /// </summary>
        /// <param name="jsonNode">The JSON node to hold; stored without cloning. The reference is null when none can be derived from it.</param>
        public WrapperNode(JsonNode? jsonNode)
        {
            this.jsonNode = jsonNode;
            wrapperUniqueReference = jsonNode?.WrapperUniqueReference();
        }

        /// <summary>
        /// Gets a deep clone of the held JSON node, or null when the node holds none.
        /// </summary>
        public JsonNode? JsonNode
        {
            get
            {
                return jsonNode?.DeepClone();
            }
        }

        /// <summary>
        /// Gets the wrapper unique reference identifying the node, or null when it has none.
        /// </summary>
        public IWrapperUniqueReference? WrapperUniqueReference
        {
            get
            {
                return wrapperUniqueReference;
            }
        }

        /// <summary>
        /// Determines whether the specified object is a <see cref="WrapperNode"/> with the same hash code, i.e. the same wrapper unique reference text.
        /// </summary>
        /// <param name="object">The object to compare with this node.</param>
        /// <returns>true if <paramref name="object"/> is a <see cref="WrapperNode"/> with an equal hash code; otherwise, false.</returns>
        public override bool Equals(object? @object)
        {
            WrapperNode? WrapperNode = @object as WrapperNode;
            if (WrapperNode == null)
            {
                return false;
            }

            return GetHashCode() == WrapperNode.GetHashCode();
        }

        /// <summary>
        /// Returns a hash code computed from the text of the wrapper unique reference.
        /// </summary>
        /// <returns>The hash code of the wrapper unique reference text, or -1 when the node has no reference.</returns>
        public override int GetHashCode()
        {
            return wrapperUniqueReference == null ? -1 : wrapperUniqueReference.ToString().GetHashCode();
        }

        /// <summary>
        /// Gets the unique reference (a <see cref="GuidReference"/> or <see cref="UniqueIdReference"/>) that the node's wrapper unique reference wraps.
        /// </summary>
        /// <returns>The wrapped unique reference, or null when the node has no wrapper unique reference.</returns>
        public UniqueReference? GetUniqueReference()
        {
            return wrapperUniqueReference?.UniqueReference();
        }

        /// <summary>
        /// Gets new wrapper nodes for the child nodes of type <typeparamref name="TJsonNode"/> found in the held JSON object, searching arrays recursively.
        /// </summary>
        /// <typeparam name="TJsonNode">The type of JSON node to collect.</typeparam>
        /// <param name="includeNested">true to also search inside child JSON objects; otherwise, only direct children and array items are searched.</param>
        /// <param name="wrapState">Filters the result: <see cref="WrapState.Wrapped"/> keeps only wrapper unique reference objects, <see cref="WrapState.Unwrapped"/> excludes them, <see cref="WrapState.Undefined"/> keeps all.</param>
        /// <returns>The matching wrapper nodes, or null when the held node is null, a <see cref="JsonValue"/> or a <see cref="JsonArray"/>.</returns>
        public HashSet<WrapperNode>? GetWrapperNodes<TJsonNode>(bool includeNested, WrapState wrapState = WrapState.Undefined) where TJsonNode : JsonNode
        {
            if (jsonNode == null || jsonNode is JsonValue)
            {
                return null;
            }

            if (jsonNode is JsonObject jsonObject)
            {
                return jsonObject.WrapperNodes<TJsonNode>(includeNested, wrapState);
            }

            return null;
        }

        /// <summary>
        /// Gets new wrapper nodes for the child nodes of type <typeparamref name="TJsonNode"/> found in the held JSON object, without searching inside child JSON objects.
        /// </summary>
        /// <typeparam name="TJsonNode">The type of JSON node to collect.</typeparam>
        /// <param name="wrapState">Filters the result: <see cref="WrapState.Wrapped"/> keeps only wrapper unique reference objects, <see cref="WrapState.Unwrapped"/> excludes them, <see cref="WrapState.Undefined"/> keeps all.</param>
        /// <returns>The matching wrapper nodes, or null when the held node is null, a <see cref="JsonValue"/> or a <see cref="JsonArray"/>.</returns>
        public HashSet<WrapperNode>? GetWrapperNodes<TJsonNode>(WrapState wrapState = WrapState.Undefined) where TJsonNode : JsonNode
        {
            return GetWrapperNodes<TJsonNode>(false, wrapState);
        }

        /// <summary>
        /// Gets the wrapper unique references that appear as child objects of the held JSON object, searching arrays recursively.
        /// </summary>
        /// <returns>The wrapper unique references, or null when the held node is null, a <see cref="JsonValue"/> or a <see cref="JsonArray"/>.</returns>
        public HashSet<IWrapperUniqueReference>? GetWrapperUniqueReferences()
        {
            if (jsonNode == null || jsonNode is JsonValue)
            {
                return null;
            }

            if (jsonNode is JsonObject jsonObject)
            {
                return jsonObject.WrapperUniqueReferences();
            }

            return null;
        }

        /// <summary>
        /// Determines whether the held JSON object has no direct child that is a wrapper unique reference object.
        /// </summary>
        /// <returns>true if no direct child is a wrapper unique reference object (also when the held node is not a JSON object); otherwise, false.</returns>
        public bool IsUnwrapped()
        {
            return IsUnwrapped(out _);
        }

        /// <summary>
        /// Determines whether the held JSON object has no direct child that is a wrapper unique reference object, and returns the ones found.
        /// </summary>
        /// <param name="wrapperNodes_Wrapped">When this method returns, contains the direct children that are wrapper unique reference objects, or null when the held node is not a JSON object.</param>
        /// <returns>true if no direct child is a wrapper unique reference object; otherwise, false.</returns>
        public bool IsUnwrapped(out HashSet<WrapperNode>? wrapperNodes_Wrapped)
        {
            wrapperNodes_Wrapped = GetWrapperNodes<JsonObject>(WrapState.Wrapped);
            return wrapperNodes_Wrapped == null || wrapperNodes_Wrapped.Count == 0;
        }

        /// <summary>
        /// Determines whether the held JSON object has no child that is a wrapper unique reference object, and returns the ones found.
        /// </summary>
        /// <param name="includeNested">true to also search inside child JSON objects; otherwise, only direct children and array items are searched.</param>
        /// <param name="wrapperNodes_Wrapped">When this method returns, contains the children that are wrapper unique reference objects, or null when the held node is not a JSON object.</param>
        /// <returns>true if no searched child is a wrapper unique reference object; otherwise, false.</returns>
        public bool IsUnwrapped(bool includeNested, out HashSet<WrapperNode>? wrapperNodes_Wrapped)
        {
            wrapperNodes_Wrapped = GetWrapperNodes<JsonObject>(includeNested, WrapState.Wrapped);
            return wrapperNodes_Wrapped == null || wrapperNodes_Wrapped.Count == 0;
        }

        /// <summary>
        /// Determines whether every direct child JSON object of the held JSON object is a wrapper unique reference object.
        /// </summary>
        /// <returns>true if no direct child JSON object holds full content (also when the held node is not a JSON object); otherwise, false.</returns>
        public bool IsWrapped()
        {
            return IsWrapped(out _);
        }

        /// <summary>
        /// Determines whether every direct child JSON object of the held JSON object is a wrapper unique reference object, and returns the ones that are not.
        /// </summary>
        /// <param name="wrapperNodes_Unwrapped">When this method returns, contains the direct child JSON objects that are not wrapper unique reference objects, or null when the held node is not a JSON object.</param>
        /// <returns>true if no direct child JSON object holds full content; otherwise, false.</returns>
        public bool IsWrapped(out HashSet<WrapperNode>? wrapperNodes_Unwrapped)
        {
            wrapperNodes_Unwrapped = GetWrapperNodes<JsonObject>(WrapState.Unwrapped);
            return wrapperNodes_Unwrapped == null || wrapperNodes_Unwrapped.Count == 0;
        }

        /// <summary>
        /// Determines whether every child JSON object of the held JSON object is a wrapper unique reference object, and returns the ones that are not.
        /// </summary>
        /// <param name="includeNested">true to also search inside child JSON objects; otherwise, only direct children and array items are searched.</param>
        /// <param name="wrapperNodes_Unwrapped">When this method returns, contains the child JSON objects that are not wrapper unique reference objects, or null when the held node is not a JSON object.</param>
        /// <returns>true if no searched child JSON object holds full content; otherwise, false.</returns>
        public bool IsWrapped(bool includeNested, out HashSet<WrapperNode>? wrapperNodes_Unwrapped)
        {
            wrapperNodes_Unwrapped = GetWrapperNodes<JsonObject>(includeNested, WrapState.Unwrapped);
            return wrapperNodes_Unwrapped == null || wrapperNodes_Unwrapped.Count == 0;
        }

        /// <summary>
        /// Determines whether the held node is itself a serialized <see cref="WrapperUniqueIdReference"/> or <see cref="WrapperGuidReference"/>.
        /// </summary>
        /// <returns>true if the held node is a JSON object whose type is a wrapper unique reference; otherwise, false.</returns>
        public bool IsWrapperUniqueReference()
        {
            if (jsonNode is JsonObject jsonObject)
            {
                return jsonObject.IsWrapperUniqueReference();
            }

            return false;
        }

        /// <summary>
        /// Replaces the held node with its unwrapped form, resolving wrapper unique reference objects recursively from the cluster.
        /// </summary>
        /// <param name="wrapperNodeCluster">The cluster to resolve wrapper unique references from; the unwrapped node is added to it.</param>
        /// <param name="missingWrapperUniquReferences">When this method returns, contains the wrapper unique references that could not be resolved, or null when the held node is null or a <see cref="JsonValue"/>, or the cluster is null.</param>
        /// <returns>true if the node was unwrapped and every reference was resolved; false when the held node is null or a <see cref="JsonValue"/>, the cluster is null, the node cannot be resolved, or any reference is missing.</returns>
        public bool Unwrap(WrapperNodeCluster? wrapperNodeCluster, out HashSet<IWrapperUniqueReference>? missingWrapperUniquReferences)
        {
            missingWrapperUniquReferences = null;

            if (jsonNode == null)
            {
                return false;
            }

            if (jsonNode is JsonValue)
            {
                return false;
            }

            WrapperNode? wrapperNode = Modify.Unwrap(wrapperNodeCluster, this, out missingWrapperUniquReferences);
            if (wrapperNode == null)
            {
                return false;
            }

            jsonNode = wrapperNode.JsonNode;

            return missingWrapperUniquReferences == null || missingWrapperUniquReferences.Count == 0;
        }

        /// <summary>
        /// Replaces the referenceable child objects of the held node with wrapper unique reference objects.
        /// </summary>
        /// <returns>true if at least one child object was replaced; otherwise, false (also when the held node is null or a <see cref="JsonValue"/>).</returns>
        public bool Wrap()
        {
            return Wrap(out _);
        }

        /// <summary>
        /// Replaces the referenceable child objects of the held node with wrapper unique reference objects, and returns the replaced objects as wrapper nodes.
        /// </summary>
        /// <param name="wrapperNodes">When this method returns, contains a wrapper node for each replaced child object, or null when nothing was replaced.</param>
        /// <returns>true if at least one child object was replaced; otherwise, false (also when the held node is null or a <see cref="JsonValue"/>).</returns>
        public bool Wrap(out HashSet<WrapperNode>? wrapperNodes)
        {
            wrapperNodes = null;
            if (jsonNode == null)
            {
                return false;
            }

            if (jsonNode is JsonValue)
            {
                return false;
            }

            Dictionary<IWrapperUniqueReference, JsonObject> dictionary = [];
            if (jsonNode is JsonObject jsonObject)
            {
                jsonNode = Query.Wrap(jsonObject, ref dictionary);
            }
            else if (jsonNode is JsonArray jsonArray)
            {
                jsonNode = Query.Wrap(jsonArray, ref dictionary);
            }

            if (dictionary == null || dictionary.Count == 0)
            {
                return false;
            }

            wrapperNodes = [];
            foreach (KeyValuePair<IWrapperUniqueReference, JsonObject> keyValuePair in dictionary)
            {
                wrapperNodes.Add(new WrapperNode(keyValuePair.Key, keyValuePair.Value));
            }

            return true;
        }
    }
}