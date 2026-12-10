using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Mindee.Parsing;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Outputs produced by active postprocessings, keyed by name.
    /// </summary>
    [JsonConverter(typeof(ComputedFieldsJsonConverter))]
    public class ComputedFields : Dictionary<string, DynamicComputedField>
    {
        /// <summary>
        /// Pretty-prints the dictionary with an optional indentation level.
        /// </summary>
        /// <param name="indent">Indent level (each level equals two spaces).</param>
        /// <returns>String representation matching SDK conventions.</returns>
        public string ToString(int indent)
        {
            if (Count == 0)
            {
                return string.Empty;
            }

            var padding = new string(' ', System.Math.Max(0, indent * 2));
            var builder = new StringBuilder();

            foreach (var fieldPair in this)
            {
                var fieldValue = fieldPair.Value;
                var line = new StringBuilder();

                line.Append(padding)
                    .Append(':')
                    .Append(fieldPair.Key)
                    .Append(':');

                if (fieldValue != null)
                {
                    if (fieldValue.Type == ComputedFieldType.List && fieldValue.ListField != null && fieldValue.ListField.Items.Count > 0)
                    {
                        line.Append(fieldValue.ListField.ToString(indent));
                    }
                    else if (fieldValue.Type == ComputedFieldType.Object && fieldValue.ObjectField != null)
                    {
                        line.Append('\n').Append(fieldValue.ObjectField.ToString(indent));
                    }
                    else if (fieldValue.SimpleField != null)
                    {
                        var simpleText = fieldValue.SimpleField.ToString();
                        if (!string.IsNullOrEmpty(simpleText))
                        {
                            line.Append(' ').Append(simpleText);
                        }
                    }
                }

                builder.AppendLine(line.ToString());
            }

            var summary = builder.ToString().TrimEnd('\n', '\r');
            return SummaryHelper.Clean(summary);
        }

        /// <summary>
        /// Default string representation.
        /// </summary>
        public override string ToString()
        {
            return ToString(0);
        }
    }
}
