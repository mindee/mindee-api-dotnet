using System;
using System.Collections.Generic;

namespace Mindee.V2.ClientOptions
{
    /// <summary>
    /// Base parameters for classification-based products.
    /// </summary>
    public abstract class BaseClassifierProductParameters : BaseProductParameters
    {
        /// <summary>
        /// Pass additional context to the extraction model chained to this utility inference.
        /// </summary>
        public string ExtractionTextContext { get; }

        /// <summary>
        /// Base constructor for classification-based products.
        /// </summary>
        /// <param name="modelId"><see cref="BaseProductParameters.ModelId" /></param>
        /// <param name="alias"><see cref="BaseProductParameters.Alias" /></param>
        /// <param name="webhookIds"><see cref="BaseProductParameters.WebhookIds" /></param>
        /// <param name="extractionTextContext"><see cref="ExtractionTextContext" /></param>
        protected BaseClassifierProductParameters(
            string modelId,
            string alias,
            List<string> webhookIds,
            string extractionTextContext) : base(modelId, alias, webhookIds)
        {
            if (extractionTextContext == "")
                throw new ArgumentException("ExtractionTextContext cannot be an empty string.", nameof(extractionTextContext));
            ExtractionTextContext = extractionTextContext;
        }

        /// <inheritdoc />
        public override Dictionary<string, string> GetRequestParameters()
        {
            var parameters = base.GetRequestParameters();

            if (ExtractionTextContext != null)
                parameters.Add("extraction_text_context", ExtractionTextContext);

            return parameters;
        }
    }
}
