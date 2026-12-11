using System.Collections.Generic;
using System.Text.Json.Serialization;
using Mindee.Parsing;

namespace Mindee.V2.Parsing.Inference.Field
{
    /// <summary>
    ///     Field having a single value.
    /// </summary>
    [JsonConverter(typeof(SimpleFieldJsonConverter))]
    public class SimpleField : BaseField
    {
        /// <summary>
        ///     Field value, one of: string, bool, int, double, null.
        /// </summary>
        [JsonPropertyName("value")]
        public dynamic Value { get; set; }

        /// <summary>
        ///     Represents a field with a single value.
        ///     Inherits from the <see cref="BaseField" /> class.
        ///     <param name="value">
        ///         <see cref="Value" />
        ///     </param>
        ///     <param name="confidence">
        ///         <see cref="BaseField.Confidence" />
        ///     </param>
        ///     <param name="locations">
        ///         <see cref="BaseField.Locations" />
        ///     </param>
        /// </summary>
        public SimpleField(dynamic value, FieldConfidence? confidence, List<FieldLocation> locations) : base(confidence,
            locations)
        {
            Value = value;
        }

        /// <summary>
        ///     String representation of the field.
        ///     Checks that integers get displayed with proper formatting.
        /// </summary>
        public override string ToString()
        {
            return SummaryHelper.FormatDynamic(Value);
        }
    }
}
