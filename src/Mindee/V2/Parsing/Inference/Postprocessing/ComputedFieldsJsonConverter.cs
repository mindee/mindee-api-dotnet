using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    ///     Custom deserializer for <see cref="ComputedFields" />
    /// </summary>
    [Serializable]
    [JsonConverter(typeof(ComputedFieldsJsonConverter))]
    public class ComputedFieldsJsonConverter : JsonConverter<ComputedFields>
    {
        /// <summary>
        ///     <see cref="Read(ref Utf8JsonReader, Type, JsonSerializerOptions)" />
        /// </summary>
        public override ComputedFields Read(ref Utf8JsonReader reader, Type typeToConvert,
            JsonSerializerOptions options)
        {
            var fields = new ComputedFields();
            return fields;
        }

        /// <summary>
        ///     <see cref="Write(Utf8JsonWriter, ComputedFields, JsonSerializerOptions)" />
        /// </summary>
        public override void Write(Utf8JsonWriter writer, ComputedFields value, JsonSerializerOptions options)
        {
            throw new NotSupportedException();
        }
    }
}
