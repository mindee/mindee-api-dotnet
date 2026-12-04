using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using Mindee.V2.Product;
using Mindee.V2.Product.Extraction.Params;

namespace Mindee.UnitTests.V2.Product.Extraction
{
    [Trait("Category", "V2")]
    [Trait("Category", "ExtractionInference Parameter")]
    public class ExtractionParametersTest
    {
        private const string ModelId = "test-model-id";
        private const string ReplacePath = Constants.V2ProductPath + "extraction/data_schema_replace_param.json";
        private static readonly Dictionary<string, object> ExpectedDataSchemaDict;
        private static readonly string ExpectedDataSchemaString;
        private static readonly DataSchema ExpectedDataSchemaInstance;

        static ExtractionParametersTest()
        {
            var fileContent = File.ReadAllText(ReplacePath).Trim();
            ExpectedDataSchemaDict = JsonSerializer.Deserialize<Dictionary<string, object>>(fileContent) ??
                                     new Dictionary<string, object>();
            ExpectedDataSchemaString = JsonSerializer.Serialize(ExpectedDataSchemaDict,
                new JsonSerializerOptions
                {
                    WriteIndented = false,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
            ExpectedDataSchemaInstance = new DataSchema(ExpectedDataSchemaDict);
        }

        [Fact(DisplayName = "should init with only required parameters")]
        public void Parameters_MustInitWithRequired()
        {
            var productParams = new ExtractionParameters(ModelId);
            Assert.Equal(ModelId, productParams.ModelId);

            var requestParams = productParams.GetRequestParameters();
            Assert.Equal(ModelId, requestParams["model_id"]);
            Assert.False(requestParams.ContainsKey("alias"));
            Assert.False(requestParams.ContainsKey("webhook_ids"));
            Assert.False(requestParams.ContainsKey("rag"));
            Assert.False(requestParams.ContainsKey("raw_text"));
            Assert.False(requestParams.ContainsKey("polygon"));
            Assert.False(requestParams.ContainsKey("confidence"));
            Assert.False(requestParams.ContainsKey("text_context"));
            Assert.False(requestParams.ContainsKey("data_schema"));

            var productAttributes = productParams.GetType().GetCustomAttribute<ProductAttributes>();
            Assert.Equal("extraction", productAttributes?.Slug);
        }

        [Fact(DisplayName = "should init with all parameters")]
        public void Parameters_MustInitWithAll()
        {
            var productParams = new ExtractionParameters(
                ModelId,
                alias: "test-alias",
                webhookIds: new List<string> { "webhook-1", "webhook-2" },
                rag: true,
                rawText: false,
                polygon: true,
                confidence: false,
                textContext: "test context",
                dataSchema: ExpectedDataSchemaString);

            var requestParams = productParams.GetRequestParameters();
            Assert.Equal(ModelId, requestParams["model_id"]);
            Assert.Equal("test-alias", requestParams["alias"]);
            Assert.Equal("webhook-1,webhook-2", requestParams["webhook_ids"]);
            Assert.Equal("true", requestParams["rag"]);
            Assert.Equal("false", requestParams["raw_text"]);
            Assert.Equal("true", requestParams["polygon"]);
            Assert.Equal("false", requestParams["confidence"]);
            Assert.Equal("test context", requestParams["text_context"]);
            Assert.Equal(ExpectedDataSchemaString, requestParams["data_schema"]);
        }

        [Trait("Feature", "Data Schema")]
        public class DataSchemaTests
        {
            [Fact(DisplayName = "should leave unset when not provided")]
            public void DataSchema_ShouldLeaveUnsetWhenNotProvided()
            {
                var productParams = new ExtractionParameters(ModelId);
                Assert.Null(productParams.DataSchema);

                var requestParams = productParams.GetRequestParameters();
                Assert.False(requestParams.ContainsKey("data_schema"));
            }

            [Fact(DisplayName = "should initialize from a string")]
            public void DataSchemaString_ShouldInitialize()
            {
                var productParams = new ExtractionParameters(ModelId, dataSchema: ExpectedDataSchemaString);
                Assert.Equal(ExpectedDataSchemaString, productParams.DataSchema.ToString());

                var requestParams = productParams.GetRequestParameters();
                Assert.Equal(ExpectedDataSchemaString, requestParams["data_schema"]);
            }

            [Fact(DisplayName = "should initialize from a dictionary")]
            public void DataSchemaDict_ShouldInitialize()
            {
                var productParams = new ExtractionParameters(ModelId, dataSchema: ExpectedDataSchemaDict);
                Assert.Equal(ExpectedDataSchemaString, productParams.DataSchema.ToString());

                var requestParams = productParams.GetRequestParameters();
                Assert.Equal(ExpectedDataSchemaString, requestParams["data_schema"]);
            }

            [Fact(DisplayName = "should initialize from an object instance")]
            public void DataSchemaInstance_ShouldInitialize()
            {
                var productParams = new ExtractionParameters(ModelId, dataSchema: ExpectedDataSchemaInstance);
                Assert.Equal(ExpectedDataSchemaString, productParams.DataSchema.ToString());

                var requestParams = productParams.GetRequestParameters();
                Assert.Equal(ExpectedDataSchemaString, requestParams["data_schema"]);
            }
        }
    }
}
