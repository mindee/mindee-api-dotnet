using System.Collections.Generic;
using Mindee.V2.ClientOptions;

namespace Mindee.V2.Product.Split.Params
{
    /// <summary>
    ///     Parameters for sending a file to a Split product.
    /// </summary>
    [ProductAttributes("split")]
    public class SplitParameters : BaseClassifierProductParameters
    {
        /// <summary>
        /// Split parameters to set when sending a file.
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alias"></param>
        /// <param name="webhookIds"></param>
        /// <param name="extractionTextContext"><see cref="BaseClassifierProductParameters.ExtractionTextContext" /></param>
        public SplitParameters(
            string modelId,
            string alias = null,
            List<string> webhookIds = null,
            string extractionTextContext = null) : base(modelId, alias, webhookIds, extractionTextContext) { }
    }
}
