using System.Text.Json;
using Mindee.V2.Parsing.Inference.Postprocessing;

namespace Mindee.UnitTests.V2.Parsing.Inference
{
    /// <summary>
    /// Tests for <see cref="DynamicComputedField" />.
    /// </summary>
    [Trait("Category", "V2")]
    [Trait("Category", "DynamicComputedField")]
    public class DynamicComputedFieldTest
    {
        /// <summary>
        /// Deserializing an object computed field with "fields": null and an error
        /// should recognize it as an ObjectComputedField and retain the error.
        /// </summary>
        [Fact(DisplayName = "object computed field with null fields and an error must be recognized as object")]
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
        [Fact(DisplayName = "object computed field with populated fields and no error must be recognized as object")]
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
            Assert.Equal("John", field.ObjectField.Fields["first_name"].SimpleField.Value);
            Assert.Equal(30.0, (double)field.ObjectField.Fields["age"].SimpleField.Value);
            Assert.Equal("John", field.ObjectField.SimpleFields["first_name"].Value);
            Assert.Equal(30.0, (double)field.ObjectField.SimpleFields["age"].Value);
            Assert.Null(field.Error);
            Assert.False(field.HasError);
        }

        /// <summary>
        /// Deserializing an object computed field with mixed sub-fields (simple, list, object).
        /// </summary>
        [Fact(DisplayName = "object computed field with mixed sub-fields must initialize appropriate field classes")]
        public void ObjectComputedField_WithMixedSubFields_MustInitializeAppropriateFieldClasses()
        {
            var json = """
                {
                    "fields": {
                        "name": "Jane",
                        "aliases": [
                            "J",
                            "Janey"
                        ],
                        "details": {
                            "city": "Paris"
                        }
                    },
                    "error": null
                }
                """;

            var field = JsonSerializer.Deserialize<DynamicComputedField>(json);

            Assert.NotNull(field);
            Assert.Equal(ComputedFieldType.Object, field.Type);
            Assert.NotNull(field.ObjectField);

            // Simple sub-field
            var nameField = field.ObjectField.Fields["name"];
            Assert.Equal(ComputedFieldType.Simple, nameField.Type);
            Assert.NotNull(nameField.SimpleField);
            Assert.Equal("Jane", nameField.SimpleField.Value);
            Assert.Equal("Jane", field.ObjectField.SimpleFields["name"].Value);

            // List sub-field
            var aliasesField = field.ObjectField.Fields["aliases"];
            Assert.Equal(ComputedFieldType.List, aliasesField.Type);
            Assert.NotNull(aliasesField.ListField);
            Assert.Equal(2, aliasesField.ListField.Items.Count);
            Assert.Equal("J", aliasesField.ListField.Items[0].SimpleField.Value);
            Assert.Equal("Janey", aliasesField.ListField.Items[1].SimpleField.Value);
            Assert.Equal(2, field.ObjectField.ListFields["aliases"].Items.Count);

            // Object sub-field
            var detailsField = field.ObjectField.Fields["details"];
            Assert.Equal(ComputedFieldType.Object, detailsField.Type);
            Assert.NotNull(detailsField.ObjectField);
            Assert.Equal("Paris", detailsField.ObjectField.Fields["city"].SimpleField.Value);
            Assert.Equal("Paris", field.ObjectField.ObjectFields["details"].Fields["city"].SimpleField.Value);
        }
    }
}
