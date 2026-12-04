using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to an IEnumerable of the specified type.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted IEnumerable, or null if conversion failed.</param>
        /// <param name="type">The target enumerable type.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_Enumerable(object @object, out IEnumerable? result, Type type)
        {
            result = default;

            if (@object is JsonElement jsonElement && jsonElement.ValueKind == System.Text.Json.JsonValueKind.Array)
            {
                // We can treat JsonElement array as an IEnumerable of its elements
                @object = jsonElement.EnumerateArray();
            }

            if (type.IsArray)
            {
                Type elementType = type.GetElementType();

                if (@object is IEnumerable enumerable)
                {
                    List<object?> objects = [];
                    foreach (object? object_Temp in enumerable)
                    {
                        if (TryConvert(object_Temp, out object? @object_Converted, elementType))
                        {
                            objects.Add(@object_Converted);
                        }
                    }

                    Array array = Array.CreateInstance(elementType, objects.Count);
                    for (int i = 0; i < objects.Count; i++)
                    {
                        array.SetValue(objects[i], i);
                    }

                    result = array;
                    return true;
                }
                else if (TryConvert(@object, out object? @object_Converted, elementType))
                {
                    Array array = Array.CreateInstance(elementType, 1);
                    array.SetValue(object_Converted, 0);
                    result = array;
                    return true;
                }
            }

            if (type.IsGenericType)
            {
                MethodInfo? methodInfo = Settings.ConversionManager.GetMethodInfo(type); //type.GetMethod("Add");
                if (methodInfo is not null)
                {
                    Type elementType = type.GetGenericArguments()[0];
                    object enumerable = Activator.CreateInstance(type);

                    if (@object is IEnumerable enumerable_Temp)
                    {
                        foreach (object? object_Temp in enumerable_Temp)
                        {
                            if (TryConvert(object_Temp, out object? @object_Converted, elementType))
                            {
                                methodInfo.Invoke(enumerable, [@object_Converted]);
                            }
                        }
                        result = (IEnumerable)enumerable;
                        return true;
                    }
                    else
                    {
                        if (TryConvert(@object, out object? @object_Converted, elementType))
                        {
                            methodInfo.Invoke(enumerable, [@object_Converted]);
                            result = (IEnumerable)enumerable;
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}