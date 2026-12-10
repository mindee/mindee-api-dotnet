using System;
using System.Collections.Generic;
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
            var jsonObject = JsonSerializer.Deserialize<JsonObject>(ref reader, options);
            if (jsonObject == null)
            {
                return null;
            }

            PostprocessingError error = null;
            if (jsonObject.TryGetPropertyValue("error", out var errorNode) && errorNode != null)
            {
                error = errorNode.Deserialize<PostprocessingError>(options);
            }

            // -------- LIST COMPUTED FIELD --------
            if (jsonObject.TryGetPropertyValue("items", out var itemsNode) &&
                itemsNode is JsonArray itemsArray)
            {
                var listField = new ListComputedField(error: error);
                foreach (var item in itemsArray)
                {
                    if (item != null)
                    {
                        listField.Items.Add(item.Deserialize<DynamicComputedField>(options));
                    }
                }

                return new DynamicComputedField(ComputedFieldType.List, listField: listField);
            }

            // -------- OBJECT COMPUTED FIELD --------
            if (jsonObject.TryGetPropertyValue("fields", out var nestedFieldsNode))
            {
                Dictionary<string, dynamic> dict = null;
                if (nestedFieldsNode is JsonObject nestedFieldsObj)
                {
                    dict = new Dictionary<string, dynamic>();
                    foreach (var field in nestedFieldsObj)
                    {
                        dict.Add(field.Key, DeserializeJsonNode(field.Value));
                    }
                }

                var objectField = new ObjectComputedField(dict, error);
                return new DynamicComputedField(ComputedFieldType.Object, objectField: objectField);
            }

            // -------- SIMPLE COMPUTED FIELD --------
            dynamic val = null;
            if (jsonObject.TryGetPropertyValue("value", out var valueNode) && valueNode != null)
            {
                val = DeserializeJsonNode(valueNode);
            }

            var simpleField = new SimpleComputedField(val, error);
            return new DynamicComputedField(ComputedFieldType.Simple, simpleField: simpleField);
        }

        private static object DeserializeJsonNode(JsonNode node)
        {
            if (node == null)
            {
                return null;
            }

            if (node is JsonValue jsonValue)
            {
                var kind = jsonValue.GetValueKind();
                switch (kind)
                {
                    case JsonValueKind.True:
                        return true;
                    case JsonValueKind.False:
                        return false;
                    case JsonValueKind.Number:
                        if (jsonValue.TryGetValue<double>(out var doubleVal))
                        {
                            return doubleVal;
                        }
                        return jsonValue.ToString();
                    case JsonValueKind.String:
                        return jsonValue.GetValue<string>();
                    case JsonValueKind.Null:
                    case JsonValueKind.Undefined:
                        return null;
                    default:
                        return jsonValue.ToString();
                }
            }

            if (node is JsonArray jsonArray)
            {
                var list = new List<object>();
                foreach (var item in jsonArray)
                {
                    list.Add(DeserializeJsonNode(item));
                }

                return list;
            }

            if (node is JsonObject childObject)
            {
                var dict = new Dictionary<string, dynamic>();
                foreach (var kvp in childObject)
                {
                    dict.Add(kvp.Key, DeserializeJsonNode(kvp.Value));
                }

                return dict;
            }

            return null;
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
