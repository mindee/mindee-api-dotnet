using System.Text.Json.Serialization;
using Mindee.Parsing;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Holds a single primitive computed value.
    /// </summary>
    public class SimpleComputedField : BaseComputedField
    {
        /// <summary>
        /// Field value, one of: string, bool, double, null.
        /// </summary>
        [JsonPropertyName("value")]
        public dynamic Value { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimpleComputedField" /> class.
        /// </summary>
        /// <param name="value">Primitive value.</param>
        /// <param name="error">Optional error.</param>
        public SimpleComputedField(dynamic value = null, PostprocessingError error = null)
            : base(error)
        {
            Value = value;
        }

        /// <summary>
        /// String representation of the field.
        /// </summary>
        public override string ToString()
        {
            return SummaryHelper.FormatDynamic(Value);
        }
    }
}
