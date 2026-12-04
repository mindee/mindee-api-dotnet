using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Dynamic wrapper for computed fields.
    /// </summary>
    [JsonConverter(typeof(DynamicComputedFieldJsonConverter))]
    public class DynamicComputedField
    {
        /// <summary>
        /// The type of computed field.
        /// </summary>
        public ComputedFieldType Type { get; set; }

        /// <summary>
        /// Value as simple field.
        /// </summary>
        public SimpleComputedField SimpleField { get; set; }

        /// <summary>
        /// Value as list field.
        /// </summary>
        public ListComputedField ListField { get; set; }

        /// <summary>
        /// Value as object field.
        /// </summary>
        public ObjectComputedField ObjectField { get; set; }

        /// <summary>
        /// Error produced during postprocessing, if any.
        /// </summary>
        public PostprocessingError Error =>
            SimpleField?.Error ?? ListField?.Error ?? ObjectField?.Error;

        /// <summary>
        /// Whether this computed field has an error.
        /// </summary>
        public bool HasError => Error != null;

        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicComputedField" /> class.
        /// </summary>
        public DynamicComputedField(
            ComputedFieldType type = ComputedFieldType.Simple,
            SimpleComputedField simpleField = null,
            ListComputedField listField = null,
            ObjectComputedField objectField = null)
        {
            Type = type;
            SimpleField = simpleField;
            ListField = listField;
            ObjectField = objectField;
        }

        /// <summary>
        /// String representation of the computed field.
        /// </summary>
        public override string ToString() => Type switch
        {
            ComputedFieldType.Simple => SimpleField?.ToString() ?? string.Empty,
            ComputedFieldType.List => ListField?.ToString() ?? string.Empty,
            ComputedFieldType.Object => ObjectField?.ToString() ?? string.Empty,
            _ => string.Empty
        };
    }
}
