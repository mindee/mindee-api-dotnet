using System.Collections.Generic;
using Mindee.V2.ClientOptions;

namespace Mindee.V2.Product.Classification.Params
{
    /// <summary>
    ///   Parameters for sending a file to a Classification product.
    /// </summary>
    [ProductAttributes("classification")]
    public class ClassificationParameters : BaseClassifierProductParameters
    {
        /// <summary>
        /// Classification parameters to set when sending a file.
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alias"></param>
        /// <param name="webhookIds"></param>
        /// <param name="extractionTextContext"><see cref="BaseClassifierProductParameters.ExtractionTextContext" /></param>
        public ClassificationParameters(
            string modelId,
            string alias = null,
            List<string> webhookIds = null,
            string extractionTextContext = null) : base(modelId, alias, webhookIds, extractionTextContext) { }
    }
}
