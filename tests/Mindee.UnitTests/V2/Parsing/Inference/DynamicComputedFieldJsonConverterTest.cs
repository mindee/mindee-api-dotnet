using System.Text.Json;
using Mindee.V2.Parsing.Inference.Postprocessing;

namespace Mindee.UnitTests.V2.Parsing.Inference
{
    /// <summary>
    /// Tests for <see cref="DynamicComputedFieldJsonConverter" />.
    /// </summary>
    [Trait("Category", "V2")]
    [Trait("Category", "DynamicComputedFieldJsonConverter")]
    public class DynamicComputedFieldJsonConverterTest
    {
        /// <summary>
        /// Deserializing an object computed field with "fields": null and an error
        /// should recognize it as an ObjectComputedField and retain the error.
        /// </summary>
        [Fact]
        public void ObjectComputedField_WithNullFieldsAndError_MustBeRecognizedAsObject()
        {
            var json = """
                {
                    "fields": null,
                    "error": {
                        "code": "computation_failed",
                        "message": "Failed to compute object fields."
                    }
                }
                """;

            var field = JsonSerializer.Deserialize<DynamicComputedField>(json);

            Assert.NotNull(field);
            Assert.Equal(ComputedFieldType.Object, field.Type);
            Assert.NotNull(field.ObjectField);
            Assert.Null(field.SimpleField);
            Assert.Null(field.ListField);
            Assert.NotNull(field.ObjectField.Fields);
            Assert.Empty(field.ObjectField.Fields);
            Assert.NotNull(field.Error);
            Assert.True(field.HasError);
            Assert.Equal("computation_failed", field.Error.Code);
            Assert.Equal("Failed to compute object fields.", field.Error.Message);
            Assert.Same(field.Error, field.ObjectField.Error);
        }

        /// <summary>
        /// Deserializing an object computed field with populated fields and no error.
        /// </summary>
        [Fact]
        public void ObjectComputedField_WithPopulatedFields_MustBeRecognizedAsObject()
        {
            var json = """
                {
                    "fields": {
                        "first_name": "John",
                        "age": 30
                    },
                    "error": null
                }
                """;

            var field = JsonSerializer.Deserialize<DynamicComputedField>(json);

            Assert.NotNull(field);
            Assert.Equal(ComputedFieldType.Object, field.Type);
            Assert.NotNull(field.ObjectField);
            Assert.Null(field.SimpleField);
            Assert.Null(field.ListField);
            Assert.Equal("John", field.ObjectField.GetValue<string>("first_name"));
            Assert.Equal(30.0, field.ObjectField.GetValue<double>("age"));
            Assert.Null(field.Error);
            Assert.False(field.HasError);
        }
    }
}
