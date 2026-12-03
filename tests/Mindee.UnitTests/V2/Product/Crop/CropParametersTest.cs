using System.Reflection;
using Mindee.V2.Product;
using Mindee.V2.Product.Crop.Params;

namespace Mindee.UnitTests.V2.Product.Crop
{
    [Trait("Category", "V2")]
    [Trait("Category", "CropInference Parameter")]
    public class CropParametersTest
    {
        private const string ModelId = "test-model-id";

        [Fact(DisplayName = "should init with only required parameters")]
        public void Parameters_MustInitWithRequired()
        {
            var productParams = new CropParameters(ModelId);
            Assert.Equal(ModelId, productParams.ModelId);

            var requestParams = productParams.GetRequestParameters();
            Assert.Equal(ModelId, requestParams["model_id"]);
            Assert.False(requestParams.ContainsKey("alias"));
            Assert.False(requestParams.ContainsKey("webhook_ids"));
            Assert.False(requestParams.ContainsKey("extraction_text_context"));

            var productAttributes = productParams.GetType().GetCustomAttribute<ProductAttributes>();
            Assert.Equal("crop", productAttributes?.Slug);
        }

        [Fact(DisplayName = "should init with all parameters")]
        public void Parameters_MustInitWithAll()
        {
            var productParams = new CropParameters(
                ModelId,
                alias: "test-alias",
                webhookIds: new List<string> { "webhook-1", "webhook-2" },
                extractionTextContext: "context");

            var requestParams = productParams.GetRequestParameters();
            Assert.Equal(ModelId, requestParams["model_id"]);
            Assert.Equal("test-alias", requestParams["alias"]);
            Assert.Equal("webhook-1,webhook-2", requestParams["webhook_ids"]);
            Assert.Equal("context", requestParams["extraction_text_context"]);
        }
    }
}
