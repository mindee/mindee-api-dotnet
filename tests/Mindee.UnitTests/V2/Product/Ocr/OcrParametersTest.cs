using System.Reflection;
using Mindee.V2.Product;
using Mindee.V2.Product.Ocr.Params;

namespace Mindee.UnitTests.V2.Product.Ocr
{
    [Trait("Category", "V2")]
    [Trait("Category", "OcrInference Parameter")]
    public class OcrParametersTest
    {
        private const string ModelId = "test-model-id";

        [Fact(DisplayName = "should init with only required parameters")]
        public void Parameters_MustInitWithRequired()
        {
            var productParams = new OcrParameters(ModelId);
            Assert.Equal(ModelId, productParams.ModelId);

            var requestParams = productParams.GetRequestParameters();
            Assert.Equal(ModelId, requestParams["model_id"]);
            Assert.False(requestParams.ContainsKey("alias"));
            Assert.False(requestParams.ContainsKey("webhook_ids"));

            var productAttributes = productParams.GetType().GetCustomAttribute<ProductAttributes>();
            Assert.Equal("ocr", productAttributes?.Slug);
        }

        [Fact(DisplayName = "should init with all parameters")]
        public void Parameters_MustInitWithAll()
        {
            var productParams = new OcrParameters(
                ModelId,
                alias: "test-alias",
                webhookIds: new List<string> { "webhook-1", "webhook-2" });

            var requestParams = productParams.GetRequestParameters();
            Assert.Equal(ModelId, requestParams["model_id"]);
            Assert.Equal("test-alias", requestParams["alias"]);
            Assert.Equal("webhook-1,webhook-2", requestParams["webhook_ids"]);
        }
    }
}
