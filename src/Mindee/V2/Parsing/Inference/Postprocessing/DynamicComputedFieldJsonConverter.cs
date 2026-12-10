using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Custom deserializer for <see cref="DynamicComputedField" />.
    /// </summary>
    [Serializable]
    public class DynamicComputedFieldJsonConverter : JsonConverter<DynamicComputedField>
    {
        /// <summary>
        /// <see cref="Read(ref Utf8JsonReader, Type, JsonSerializerOptions)" />
        /// </summary>
        public override DynamicComputedField Read(ref Utf8JsonReader reader, Type typeToConvert,
            JsonSerializerOptions options)
        {
            var jsonNode = JsonSerializer.Deserialize<JsonNode>(ref reader, options);
            if (jsonNode == null)
            {
                return null;
            }

            // Primitive value (e.g. "John", 30, true, null)
            if (jsonNode is JsonValue jsonValue)
            {
                var simpleField = new SimpleComputedField(DeserializePrimitiveValue(jsonValue));
                return new DynamicComputedField(ComputedFieldType.Simple, simpleField: simpleField);
            }

            // Raw JSON array (e.g. ["JANE"])
            if (jsonNode is JsonArray jsonArray)
            {
                var listField = new ListComputedField();
                foreach (var item in jsonArray)
                {
                    if (item != null)
                    {
                        listField.Items.Add(item.Deserialize<DynamicComputedField>(options));
                    }
                    else
                    {
                        listField.Items.Add(new DynamicComputedField(
                            ComputedFieldType.Simple, simpleField: new SimpleComputedField(null)));
                    }
                }

                return new DynamicComputedField(ComputedFieldType.List, listField: listField);
            }

            if (jsonNode is JsonObject jsonObject)
            {
                PostprocessingError error = null;
                if (jsonObject.TryGetPropertyValue("error", out var errorNode) && errorNode != null)
                {
                    error = errorNode.Deserialize<PostprocessingError>(options);
                }

                // -------- LIST COMPUTED FIELD (wrapped with "items") --------
                if (jsonObject.TryGetPropertyValue("items", out var itemsNode) &&
                    (itemsNode == null || itemsNode is JsonArray))
                {
                    var listField = new ListComputedField(error: error);
                    foreach (var item in (itemsNode as JsonArray) ?? new JsonArray())
                    {
                        if (item != null)
                        {
                            listField.Items.Add(item.Deserialize<DynamicComputedField>(options));
                        }
                        else
                        {
                            listField.Items.Add(new DynamicComputedField(ComputedFieldType.Simple, simpleField: new SimpleComputedField(null)));
                        }
                    }

                    return new DynamicComputedField(ComputedFieldType.List, listField: listField);
                }

                // -------- OBJECT COMPUTED FIELD (wrapped with "fields") --------
                if (jsonObject.TryGetPropertyValue("fields", out var nestedFieldsNode))
                {
                    ComputedFields fields = null;
                    if (nestedFieldsNode is JsonObject nestedFieldsObj)
                    {
                        fields = new ComputedFields();
                        foreach (var field in nestedFieldsObj)
                        {
                            if (field.Value != null)
                            {
                                fields.Add(field.Key, field.Value.Deserialize<DynamicComputedField>(options));
                            }
                            else
                            {
                                fields.Add(field.Key, new DynamicComputedField(ComputedFieldType.Simple, simpleField: new SimpleComputedField(null)));
                            }
                        }
                    }

                    var objectField = new ObjectComputedField(fields, error);
                    return new DynamicComputedField(ComputedFieldType.Object, objectField: objectField);
                }

                // -------- SIMPLE COMPUTED FIELD (wrapped with "value") --------
                if (jsonObject.TryGetPropertyValue("value", out var valueNode))
                {
                    dynamic val = null;
                    if (valueNode != null)
                    {
                        val = DeserializePrimitiveValue(valueNode);
                    }

                    var simpleField = new SimpleComputedField(val, error);
                    return new DynamicComputedField(ComputedFieldType.Simple, simpleField: simpleField);
                }

                // -------- RAW OBJECT COMPUTED FIELD (arbitrary JSON object) --------
                var rawFields = new ComputedFields();
                foreach (var field in jsonObject)
                {
                    if (field.Key == "error" && error != null)
                    {
                        continue;
                    }

                    if (field.Value != null)
                    {
                        rawFields.Add(field.Key, field.Value.Deserialize<DynamicComputedField>(options));
                    }
                    else
                    {
                        rawFields.Add(field.Key, new DynamicComputedField(ComputedFieldType.Simple, simpleField: new SimpleComputedField(null)));
                    }
                }

                var rawObjectField = new ObjectComputedField(rawFields, error);
                return new DynamicComputedField(ComputedFieldType.Object, objectField: rawObjectField);
            }

            return null;
        }

        private static dynamic DeserializePrimitiveValue(JsonNode node)
        {
            if (node == null)
            {
                return null;
            }

            if (node is JsonValue jsonValue)
            {
                var kind = jsonValue.GetValueKind();
                return kind switch
                {
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    JsonValueKind.Number => jsonValue.TryGetValue<double>(out var doubleVal) ? doubleVal : jsonValue.ToString(),
                    JsonValueKind.String => jsonValue.GetValue<string>(),
                    JsonValueKind.Null => null,
                    JsonValueKind.Undefined => null,
                    _ => jsonValue.ToString()
                };
            }

            return node.ToString();
        }

        /// <summary>
        /// <see cref="Write(Utf8JsonWriter, DynamicComputedField, JsonSerializerOptions)" />
        /// </summary>
        public override void Write(Utf8JsonWriter writer, DynamicComputedField value, JsonSerializerOptions options)
        {
            throw new NotSupportedException();
        }
    }
}
