using System.Text;
using System.Text.Json.Serialization;
using Mindee.Parsing;
using Mindee.V2.Parsing.Inference;
using Mindee.V2.Parsing.Inference.Field;
using Mindee.V2.Parsing.Inference.Postprocessing;

namespace Mindee.V2.Product.Extraction
{
    /// <summary>
    ///     A generic feature which can represent any OTS Mindee return prediction.
    /// </summary>
    public class ExtractionResult
    {
        /// <summary>
        ///     Extracted fields, the key corresponds to the field's name in the data schema.
        /// </summary>
        [JsonPropertyName("fields")]
        public InferenceFields Fields { get; set; }

        /// <summary>
        ///     If `rawText` was activated, contains the extracted text of the document.
        /// </summary>
        [JsonPropertyName("raw_text")]
        public RawText RawText { get; set; }

        /// <summary>
        ///     If `rag` was activated, contains metadata about the RAG operation.
        /// </summary>
        [JsonPropertyName("rag")]
        public RagMetadata Rag { get; set; }

        /// <summary>
        ///     If at least one postprocessing is active, each postprocessing's computed field.
        /// </summary>
        [JsonPropertyName("computed_fields")]
        public ComputedFields ComputedFields { get; set; }

        /// <summary>
        ///     A prettier representation of the feature values.
        /// </summary>
        public override string ToString()
        {
            var strBuilder = new StringBuilder();

            strBuilder.AppendLine("Fields")
                .AppendLine("======")
                .AppendLine(Fields?.ToString() ?? string.Empty);

            if (ComputedFields != null && ComputedFields.Count > 0)
            {
                strBuilder.AppendLine()
                    .AppendLine("Computed Fields")
                    .AppendLine("===============")
                    .AppendLine(ComputedFields.ToString());
            }

            var summary = strBuilder.ToString().TrimEnd('\n', '\r');
            return SummaryHelper.Clean(summary);
        }
    }
}
