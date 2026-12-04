using DiGi.Core.Classes;
using DiGi.Core.Interfaces;
using DiGi.Core.IO.Wrapper.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace DiGi.Core.IO.Wrapper.Classes
{
    /// <summary>
    /// Cluster of <see cref="WrapperNode"/> objects keyed by wrapper type reference and wrapper unique reference, used to wrap and unwrap JSON graphs.
    /// </summary>
    internal sealed class WrapperNodeCluster : ValueCluster<WrapperTypeReference, IWrapperUniqueReference, WrapperNode>
    {
        /// <summary>
        /// Adds a new <see cref="WrapperNode"/> holding the specified JSON node to the cluster.
        /// </summary>
        /// <param name="jsonNode">The JSON node to add; stored without cloning.</param>
        /// <returns>The wrapper unique reference of the added node, or null when <paramref name="jsonNode"/> is null or the node could not be added.</returns>
        public IWrapperUniqueReference? Add(JsonNode? jsonNode)
        {
            if (jsonNode == null)
            {
                return null;
            }

            WrapperNode wrapperNode = new(jsonNode);

            return Add(wrapperNode) ? wrapperNode.WrapperUniqueReference : null;
        }

        /// <summary>
        /// Serializes the specified object to JSON and adds it to the cluster as a new <see cref="WrapperNode"/>.
        /// </summary>
        /// <param name="serializableObject">The object to serialize and add.</param>
        /// <returns>The wrapper unique reference of the added node, or null when the object is null, serializes to null or could not be added.</returns>
        public IWrapperUniqueReference? Add(ISerializableObject? serializableObject)
        {
            JsonObject? jsonObject = serializableObject?.ToJsonObject();
            if (jsonObject == null)
            {
                return null;
            }

            return Add(jsonObject);
        }

        /// <summary>
        /// Determines whether the cluster contains a node with the specified wrapper unique reference.
        /// </summary>
        /// <param name="wrapperUniqueReference">The wrapper unique reference to look up.</param>
        /// <returns>true if a node with the reference exists; otherwise, false (also when <paramref name="wrapperUniqueReference"/> is null).</returns>
        public bool Contains(IWrapperUniqueReference? wrapperUniqueReference)
        {
            if (wrapperUniqueReference == null)
            {
                return false;
            }

            return Contains(wrapperUniqueReference.WrapperTypeReference, wrapperUniqueReference);
        }

        /// <summary>
        /// Gets the node with the specified wrapper unique reference.
        /// </summary>
        /// <param name="wrapperUniqueReference">The wrapper unique reference to look up.</param>
        /// <returns>The node, or null when <paramref name="wrapperUniqueReference"/> is null or no node matches.</returns>
        public WrapperNode? GetValue(IWrapperUniqueReference? wrapperUniqueReference)
        {
            if (wrapperUniqueReference == null)
            {
                return null;
            }

            return GetValue<WrapperNode>(wrapperUniqueReference.WrapperTypeReference, wrapperUniqueReference);
        }

        /// <summary>
        /// Gets the node for the specified unique reference, converting it to a wrapper unique reference first.
        /// </summary>
        /// <param name="uniqueReference">The unique reference (a <see cref="GuidReference"/> or <see cref="UniqueIdReference"/>) to look up.</param>
        /// <returns>The node, or null when <paramref name="uniqueReference"/> is null or no node matches.</returns>
        public WrapperNode? GetValue(UniqueReference? uniqueReference)
        {
            IWrapperUniqueReference? wrapperUniqueReference = Create.WrapperUniqueReference(uniqueReference);
            if (wrapperUniqueReference == null)
            {
                return null;
            }

            return GetValue(wrapperUniqueReference);
        }

        /// <summary>
        /// Gets the node with the specified wrapper unique reference with its wrapper unique reference objects resolved recursively from the cluster.
        /// <para>The unwrapped node is added back to the cluster; unresolved references are left in place.</para>
        /// </summary>
        /// <param name="wrapperUniqueReference">The wrapper unique reference of the node to unwrap.</param>
        /// <returns>A deep clone of the unwrapped JSON node, or null when no node matches or it cannot be unwrapped.</returns>
        public JsonNode? Unwrap(IWrapperUniqueReference? wrapperUniqueReference)
        {
            WrapperNode? wrapperNode = GetValue(wrapperUniqueReference);
            if (wrapperNode == null)
            {
                return null;
            }

            wrapperNode = Modify.Unwrap(this, wrapperNode, out _);
            if (wrapperNode == null)
            {
                return null;
            }

            return wrapperNode.JsonNode;
        }

        /// <summary>
        /// Gets the nodes with the specified wrapper unique references with their wrapper unique reference objects resolved recursively from the cluster.
        /// </summary>
        /// <param name="wrapperUniqueReferences">The wrapper unique references of the nodes to unwrap.</param>
        /// <returns>The unwrapped JSON nodes, skipping references that cannot be unwrapped, or null when <paramref name="wrapperUniqueReferences"/> is null.</returns>
        public List<JsonNode>? Unwrap(IEnumerable<IWrapperUniqueReference>? wrapperUniqueReferences)
        {
            if (wrapperUniqueReferences == null)
            {
                return null;
            }

            List<JsonNode> result = [];
            foreach (IWrapperUniqueReference wrapperUniqueReference in wrapperUniqueReferences)
            {
                JsonNode? jsonNode = Unwrap(wrapperUniqueReference);
                if (jsonNode != null)
                {
                    result.Add(jsonNode);
                }
            }

            return result;
        }

        /// <summary>
        /// Wraps the node with the specified wrapper unique reference, adding its referenceable direct child objects to the cluster as separate nodes.
        /// </summary>
        /// <param name="wrapperUniqueReference">The wrapper unique reference of the node to wrap.</param>
        /// <returns>The wrapped node, or null when no node matches.</returns>
        public WrapperNode? Wrap(IWrapperUniqueReference? wrapperUniqueReference)
        {
            return Wrap(false, wrapperUniqueReference, out _);
        }

        /// <summary>
        /// Wraps the node with the specified wrapper unique reference, adding its referenceable direct child objects to the cluster as separate nodes.
        /// </summary>
        /// <param name="wrapperUniqueReference">The wrapper unique reference of the node to wrap.</param>
        /// <param name="wrapperNodes">When this method returns, contains the nodes newly added to the cluster, or null when nothing was extracted.</param>
        /// <returns>The wrapped node, or null when no node matches.</returns>
        public WrapperNode? Wrap(IWrapperUniqueReference? wrapperUniqueReference, out HashSet<WrapperNode>? wrapperNodes)
        {
            return Wrap(false, wrapperUniqueReference, out wrapperNodes);
        }

        /// <summary>
        /// Wraps the node with the specified wrapper unique reference, adding its referenceable child objects to the cluster as separate nodes.
        /// </summary>
        /// <param name="includeNested">true to wrap the newly added nodes recursively; otherwise, only the specified node is wrapped.</param>
        /// <param name="wrapperUniqueReference">The wrapper unique reference of the node to wrap.</param>
        /// <param name="wrapperNodes">When this method returns, contains the nodes newly added to the cluster, or null when nothing was extracted.</param>
        /// <returns>The wrapped node, or null when no node matches.</returns>
        public WrapperNode? Wrap(bool includeNested, IWrapperUniqueReference? wrapperUniqueReference, out HashSet<WrapperNode>? wrapperNodes)
        {
            wrapperNodes = null;

            WrapperNode? wrapperNode = GetValue(wrapperUniqueReference);
            if (wrapperNode == null)
            {
                return null;
            }

            wrapperNode.Wrap(out HashSet<WrapperNode>? wrapperNodes_Temp);
            if (wrapperNodes_Temp == null || wrapperNodes_Temp.Count == 0)
            {
                return wrapperNode;
            }

            Add(wrapperNode);

            wrapperNodes = [];
            foreach (WrapperNode wrapperNode_Temp in wrapperNodes_Temp)
            {
                if (wrapperNode_Temp == null || Contains(wrapperNode_Temp))
                {
                    continue;
                }

                if (Add(wrapperNode_Temp))
                {
                    wrapperNodes.Add(wrapperNode_Temp);
                }

                if (includeNested)
                {
                    Wrap(includeNested, wrapperNode_Temp.WrapperUniqueReference, out HashSet<WrapperNode>? wrapperNodes_Nested);
                    if (wrapperNodes_Nested != null)
                    {
                        foreach (WrapperNode wrapperNode_Nested in wrapperNodes_Nested)
                        {
                            wrapperNodes.Add(wrapperNode_Nested);
                        }
                    }
                }
            }

            return wrapperNode;
        }

        /// <summary>
        /// Wraps the nodes with the specified wrapper unique references, adding their referenceable direct child objects to the cluster as separate nodes.
        /// </summary>
        /// <param name="wrapperUniqueReferences">The wrapper unique references of the nodes to wrap.</param>
        /// <returns>The wrapped nodes, skipping references with no matching node, or null when <paramref name="wrapperUniqueReferences"/> is null.</returns>
        public List<WrapperNode>? Wrap(IEnumerable<IWrapperUniqueReference>? wrapperUniqueReferences)
        {
            if (wrapperUniqueReferences == null)
            {
                return null;
            }

            List<WrapperNode> result = [];
            foreach (IWrapperUniqueReference wrapperUniqueReference in wrapperUniqueReferences)
            {
                WrapperNode? wrapperNode = Wrap(wrapperUniqueReference);
                if (wrapperNode != null)
                {
                    result.Add(wrapperNode);
                }
            }

            return result;
        }

        /// <summary>
        /// Wraps every node in the cluster, including the nodes extracted while wrapping, until no referenceable child objects remain.
        /// </summary>
        /// <returns>The wrapped nodes, or null when the cluster returns no values.</returns>
        public List<WrapperNode>? Wrap()
        {
            List<WrapperNode> wrapperNodes = GetValues<WrapperNode>();
            if (wrapperNodes == null)
            {
                return null;
            }

            Queue<WrapperNode> wrapperNodes_Queue = new(wrapperNodes);

            List<WrapperNode> result = [];
            while (wrapperNodes_Queue.Count > 0)
            {
                WrapperNode wrapperNode = wrapperNodes_Queue.Dequeue();

                WrapperNode? wrapperNode_Wrap = Wrap(wrapperNode.WrapperUniqueReference, out HashSet<WrapperNode>? wrapperNodes_Temp);
                if (wrapperNode_Wrap != null)
                {
                    result.Add(wrapperNode_Wrap);
                }

                if (wrapperNodes_Temp != null && wrapperNodes_Temp.Count != 0)
                {
                    foreach (WrapperNode wrapperNode_Temp in wrapperNodes_Temp)
                    {
                        wrapperNodes_Queue.Enqueue(wrapperNode_Temp);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the first key of a node: the wrapper type reference of its wrapper unique reference.
        /// </summary>
        /// <param name="value">The node to get the key from.</param>
        /// <returns>The wrapper type reference, or null when the node or its reference is null.</returns>
        protected override WrapperTypeReference? GetKey_1(WrapperNode? value)
        {
            return value?.WrapperUniqueReference?.WrapperTypeReference;
        }

        /// <summary>
        /// Gets the second key of a node: its wrapper unique reference.
        /// </summary>
        /// <param name="value">The node to get the key from.</param>
        /// <returns>The wrapper unique reference, or null when the node or its reference is null.</returns>
        protected override IWrapperUniqueReference? GetKey_2(WrapperNode? value)
        {
            return value?.WrapperUniqueReference;
        }
    }
}