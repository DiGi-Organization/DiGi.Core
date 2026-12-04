using DiGi.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Attempts to convert the specified object to an <see cref="ISerializableObject"/> of the specified type.
        /// </summary>
        /// <param name="object">The object to convert.</param>
        /// <param name="result">When this method returns, contains the converted ISerializableObject, or null if conversion failed.</param>
        /// <param name="type">The target ISerializableObject type.</param>
        /// <returns>True if the conversion was successful; otherwise, false.</returns>
        public static bool TryConvert_SerializableObject(object @object, out ISerializableObject? result, Type type)
        {
            result = null;

            object? @object_Temp = @object;

            if (@object is JsonElement jsonElement)
            {
                @object_Temp = jsonElement.GetRawText();
            }

            Type? type_Object = @object_Temp?.GetType();
            if (type == null)
            {
                return false;
            }

            if (type_Object == type)
            {
                result = (ISerializableObject)@object_Temp!;
                return true;
            }

            if (@object_Temp is string @string)
            {
                List<ISerializableObject>? serializableObjects = Convert.ToDiGi<ISerializableObject>(@string);
                if (serializableObjects != null && serializableObjects.Count != 0)
                {
                    ISerializableObject serializableObject = serializableObjects.Find(x => x != null && type.IsAssignableFrom(x.GetType()));
                    if (serializableObject != null)
                    {
                        result = serializableObject;
                        return true;
                    }
                }
                else if (typeof(Classes.Color).IsAssignableFrom(type))
                {
                    if (int.TryParse(@string, out int int_color))
                    {
                        result = new Classes.Color(Convert.ToDrawing(int_color));
                        return true;
                    }
                    else
                    {
                        string value = @string;
                        if (!string.IsNullOrWhiteSpace(value) && value.Contains(","))
                        {
                            string[] values = value.Split(',');
                            if (values.Length == 3)
                            {
                                if (int.TryParse(values[0], out int r) && int.TryParse(values[1], out int g) && int.TryParse(values[2], out int b))
                                {
                                    result = new Classes.Color(System.Drawing.Color.FromArgb(r, g, b));
                                    return true;
                                }
                            }
                            else if (values.Length == 4)
                            {
                                if (int.TryParse(values[0], out int a) && int.TryParse(values[1], out int r) && int.TryParse(values[2], out int g) && int.TryParse(values[3], out int b))
                                {
                                    result = new Classes.Color(System.Drawing.Color.FromArgb(a, r, g, b));
                                    return true;
                                }
                            }
                        }
                    }
                }
            }

            if (type_Object == typeof(Classes.Color))
            {
                System.Drawing.Color color = System.Drawing.Color.Empty;
                if (TryConvert(@object_Temp, out color))
                {
                    if (color == System.Drawing.Color.Empty)
                    {
                        result = default;
                        return true;
                    }

                    result = new Classes.Color(color);
                    return true;
                }
            }

            if (type_Object == typeof(System.Drawing.Color))
            {
                result = new Classes.Color((System.Drawing.Color)@object_Temp!);
                return true;
            }

            return false;
        }
    }
}