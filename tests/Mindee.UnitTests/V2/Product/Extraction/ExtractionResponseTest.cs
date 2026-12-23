using Mindee.Geometry;
using Mindee.V2.Parsing;
using Mindee.V2.Parsing.Inference.Field;
using Mindee.V2.Product.Extraction;

namespace Mindee.UnitTests.V2.Product.Extraction
{
    [Trait("Category", "V2")]
    [Trait("Category", "Extraction Response")]
    public class ExtractionResponseTest
    {
        [Fact]
        public void FinancialDocument_WhenEmpty_HasValidProperties()
        {
            var response = LoadResponse("extraction/financial_document/blank.json");
            AssertInferenceResponse(response);

            var fields = response.Inference.Result.Fields;
            Assert.Equal(21, fields.Count);
            Assert.Empty(fields["taxes"].ListField.Items);
            Assert.NotNull(fields["supplier_address"].ObjectField);

            foreach (var field in fields)
            {
                if (field.Value == null)
                {
                    continue;
                }

                if (field.Value.Type == FieldType.ListField)
                {
                    Assert.NotNull(field.Value.ListField);
                    Assert.Null(field.Value.ObjectField);
                    Assert.Null(field.Value.SimpleField);
                }
                else if (field.Value.Type == FieldType.ObjectField)
                {
                    Assert.NotNull(field.Value.ObjectField);
                    Assert.Null(field.Value.ListField);
                    Assert.Null(field.Value.SimpleField);
                }
                else
                {
                    Assert.NotNull(field.Value.SimpleField);
                    Assert.Null(field.Value.ListField);
                    Assert.Null(field.Value.ObjectField);
                }
            }
        }

        [Fact]
        public void FinancialDocument_WhenComplete_HasValidProperties()
        {
            var response = LoadResponse("extraction/financial_document/complete.json");
            AssertInferenceResponse(response);

            var activeOptions = response.Inference.ActiveOptions;
            Assert.NotNull(activeOptions);
            Assert.False(activeOptions.Rag);
            Assert.False(activeOptions.Polygon);
            Assert.False(activeOptions.Confidence);
            Assert.False(activeOptions.RawText);

            var fields = response.Inference.Result.Fields;
            Assert.Equal(21, fields.Count);
            Assert.Single(fields["taxes"].ListField.Items);
            Assert.NotNull(fields["taxes"].ToString());
            Assert.Equal(3, fields["taxes"].ListField.Items.First().ObjectField.Fields.Count);
            Assert.Equal(31.5, fields["taxes"].ListField.Items.First().ObjectField.Fields["base"].SimpleField.Value);
            Assert.Equal(195.0, fields["total_net"].SimpleField.Value);
            Assert.Null(fields["tips_gratuity"].SimpleField.Value);

            Assert.NotNull(fields["supplier_address"].ObjectField);
            Assert.NotNull(fields["supplier_address"].ObjectField.Fields["country"]);
            Assert.Equal("USA", fields["supplier_address"].ObjectField.Fields["country"].SimpleField.Value);
            Assert.Equal("USA", fields["supplier_address"].ObjectField.Fields["country"].ToString());

            Assert.NotNull(fields["supplier_address"].ToString());
            var file = response.Inference.File;
            Assert.Equal("complete.jpg", file.Name);
            Assert.Equal(1, file.PageCount);
            Assert.Equal("image/jpeg", file.MimeType);
            Assert.Null(file.Alias);
        }


        [Fact]
        public void DeepNestedFields_AreTypedCorrectly()
        {
            var response = LoadResponse("extraction/deep_nested_fields.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;

            var fields = inference.Result.Fields;
            Assert.NotNull(fields["field_simple"].SimpleField);
            Assert.NotNull(fields["field_object"].ObjectField);

            var fieldObject = fields["field_object"].ObjectField!;
            Assert.Single(fieldObject.SimpleFields);
            Assert.Single(fieldObject.ListFields);
            Assert.Single(fieldObject.ObjectFields);
            Assert.Equal("value_2", fieldObject.GetSimpleField("sub_object_simple").Value);
            Assert.Equal(2, fieldObject.GetListField("sub_object_list").Items.Count);
            Assert.NotEmpty(fieldObject.GetObjectField("sub_object_object").Fields);
            var lvl1 = fieldObject.Fields;
            Assert.NotNull(lvl1["sub_object_list"].ListField);
            Assert.NotNull(lvl1["sub_object_object"].ObjectField);

            var subObjectObject = lvl1["sub_object_object"].ObjectField!;
            var lvl2 = subObjectObject.Fields;
            Assert.NotNull(lvl2["sub_object_object_sub_object_list"].ListField);

            var nestedList = lvl2["sub_object_object_sub_object_list"].ListField!;
            var items = nestedList.Items;
            Assert.NotEmpty(items);
            Assert.NotNull(items.First().ObjectField);

            var firstItem = items.First().ObjectField!;
            var deepSimple = firstItem.Fields["sub_object_object_sub_object_list_simple"].SimpleField!;
            Assert.Equal("value_9", deepSimple.Value);
        }

        [Fact]
        public void StandardFieldTypes_ExposesFileProperties()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;
            var file = inference.File;

            var fileName = file.Name;
            Assert.Equal("test-file-name.jpg", fileName);

            var mimeType = file.MimeType;
            Assert.Equal("image/jpeg", mimeType);

            var pageCount = file.PageCount;
            Assert.Equal(1, pageCount);

            var alias = file.Alias;
            Assert.Null(alias);
        }

        [Fact]
        public void StandardFieldTypes_RecognisesSimpleFields()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;
            var fields = inference.Result.Fields;

            var fieldSimpleString = fields["field_simple_string"].SimpleField;
            Assert.NotNull(fieldSimpleString);
            string fieldSimpleStringValue = fieldSimpleString.Value;
            Assert.Equal("field_simple_string-value", fieldSimpleStringValue);
            Assert.Equal(FieldConfidence.Certain, fieldSimpleString.Confidence);
            Assert.Equal(4, (int?)fieldSimpleString.Confidence);
            Assert.True(fieldSimpleString.Confidence >= FieldConfidence.Medium);

            Assert.NotNull(fields["field_simple_float"].SimpleField);
            double fieldSimpleFloatValue = fields["field_simple_float"].SimpleField.Value;
            Assert.Equal(1.1, fieldSimpleFloatValue);
            Assert.Equal(FieldConfidence.High, fields["field_simple_float"].SimpleField.Confidence);

            Assert.NotNull(fields["field_simple_int"].SimpleField);
            double fieldSimpleIntValue = fields["field_simple_int"].SimpleField.Value;
            Assert.Equal(12.0, fieldSimpleIntValue);
            Assert.Equal(FieldConfidence.Medium, fields["field_simple_int"].SimpleField.Confidence);

            Assert.NotNull(fields["field_simple_zero"].SimpleField);
            Assert.Equal(0.0, fields["field_simple_zero"].SimpleField.Value);
            Assert.Equal(FieldConfidence.Low, fields["field_simple_zero"].SimpleField.Confidence);

            Assert.NotNull(fields["field_simple_bool"].SimpleField);
            bool fieldSimpleBoolValue = fields["field_simple_bool"].SimpleField.Value;
            Assert.True(fieldSimpleBoolValue);
            Assert.Null(fields["field_simple_bool"].SimpleField.Confidence);

            Assert.NotNull(fields["field_simple_null"].SimpleField);
            Assert.Null(fields["field_simple_null"].SimpleField.Value);
            Assert.Null(fields["field_simple_null"].SimpleField.Confidence);
        }

        [Fact]
        public void StandardFieldTypes_RecognisesSimpleListFields()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;
            var fields = inference.Result.Fields;

            var fieldSimpleList = fields["field_simple_list"].ListField;
            Assert.NotNull(fieldSimpleList);
            Assert.Null(fieldSimpleList.Confidence);

            List<SimpleField> simpleItems = fieldSimpleList.SimpleItems;
            Assert.Equal(2, simpleItems.Count);
            foreach (var itemField in simpleItems)
            {
                string fieldValue = itemField.Value;
                Assert.NotNull(fieldValue);
            }
        }

        [Fact]
        public void StandardFieldTypes_RecognisesObjectFields()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;
            var fields = inference.Result.Fields;

            var objectField = fields["field_object"].ObjectField;
            Assert.NotNull(objectField);

            Dictionary<string, SimpleField> subFields = objectField.SimpleFields;
            var subField1 = subFields["subfield_1"];
            Assert.Equal(FieldConfidence.High, subField1.Confidence);

            foreach (var entry in subFields)
            {
                var fieldName = entry.Key;
                var subField = entry.Value;
                Assert.StartsWith("subfield_", fieldName);
                Assert.NotNull(subField.Value);
            }
        }

        [Fact]
        public void StandardFieldTypes_RecognisesObjectListFields()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;
            var fields = inference.Result.Fields;

            var fieldObjectList = fields["field_object_list"].ListField;
            Assert.NotNull(fieldObjectList);
            Assert.Null(fieldObjectList.Confidence);

            List<ObjectField> objectItems = fieldObjectList.ObjectItems;
            Assert.Equal(2, objectItems.Count);

            foreach (var itemField in objectItems)
            {
                var subFields = itemField.Fields;

                var subField1 = subFields["subfield_1"].SimpleField;
                string subFieldValue = subField1.Value;
                Assert.StartsWith("field_object_list", subFieldValue);

                foreach (var entry in subFields)
                {
                    var fieldName = entry.Key;
                    var subField = entry.Value.SimpleField;
                    Assert.StartsWith("subfield_", fieldName);
                    Assert.NotNull(subField.Value);
                }
            }
        }

        [Fact]
        public void StandardFieldTypes_ExposesUsableConfidenceAndLocations()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            AssertInferenceResponse(response);

            var inference = response.Inference;
            var fields = inference.Result.Fields;

            var simpleField = fields["field_simple_string"].SimpleField;
            Assert.Equal(FieldConfidence.Certain, simpleField.Confidence);
            Assert.NotNull(simpleField.Locations);
            List<FieldLocation> locations = simpleField.Locations;
            Assert.Single(locations);
            Assert.Equal(0, locations.First().Page);
            var polygon = locations.First().Polygon;
            Assert.Equal(new Point(0, 0), polygon[0]);
            Assert.Equal(new Point(0, 0), polygon[1]);
            Assert.Equal(new Point(1, 1), polygon[2]);
            Assert.Equal(new Point(1, 1), polygon[3]);
        }

        [Fact]
        public void RstOutput_IsValid()
        {
            var response = LoadResponse("extraction/standard_field_types.json");
            var rstOutput = File.ReadAllText(
                Constants.V2ProductPath + "extraction/standard_field_types.rst");

            var inference = response.Inference;

            Assert.NotNull(inference);

            Assert.Equal(
                UnitTestBase.NormalizeLineEndings(rstOutput),
                UnitTestBase.NormalizeLineEndings(inference.ToString())
            );
        }

        [Fact]
        public void RawText_WhenActivated_IsParsedAndExposed()
        {
            var response = LoadResponse("extraction/raw_texts.json");
            AssertInferenceResponse(response);

            var activeOptions = response.Inference.ActiveOptions;
            Assert.NotNull(activeOptions);
            Assert.False(activeOptions.Rag);
            Assert.False(activeOptions.Polygon);
            Assert.False(activeOptions.Confidence);
            Assert.True(activeOptions.RawText);
            Assert.Null(response.Inference.Result.Rag);

            var rawText = response.Inference.Result.RawText;
            Assert.NotNull(rawText);
            Assert.NotNull(rawText.Pages);
            Assert.Equal(2, rawText.Pages.Count);
            foreach (var page in rawText.Pages)
            {
                Assert.NotNull(page.Content);
            }

            Assert.Equal("This is the raw text of the first page...", rawText.Pages[0].Content);
            Assert.Equal(
                File.ReadAllText(Constants.V2ProductPath + "extraction/raw_texts.txt"),
                rawText.ToString());
        }

        [Fact]
        public void Rag_WhenMatched_ExposesMetadata()
        {
            var response = LoadResponse("extraction/rag_matched.json");
            AssertInferenceResponse(response);

            var activeOptions = response.Inference.ActiveOptions;
            Assert.NotNull(activeOptions);
            Assert.True(activeOptions.Rag);
            Assert.False(activeOptions.Polygon);
            Assert.False(activeOptions.Confidence);
            Assert.False(activeOptions.RawText);

            var rag = response.Inference.Result.Rag;
            Assert.NotNull(rag);
            Assert.NotEmpty(rag.RetrievedDocumentId);
        }

        [Fact]
        public void Rag_WhenNotMatched_ExposesMetadata()
        {
            var response = LoadResponse("extraction/rag_not_matched.json");
            AssertInferenceResponse(response);

            var activeOptions = response.Inference.ActiveOptions;
            Assert.NotNull(activeOptions);
            Assert.True(activeOptions.Rag);
            Assert.False(activeOptions.Polygon);
            Assert.False(activeOptions.Confidence);
            Assert.False(activeOptions.RawText);

            var rag = response.Inference.Result.Rag;
            Assert.NotNull(rag);
            Assert.Null(rag.RetrievedDocumentId);
        }

        [Fact]
        public void Postprocessing_WhenAllFilled_DeserializesComputedFields()
        {
            var response = LoadResponse("extraction/postprocessing/response_all_filled.json");
            AssertInferenceResponse(response);

            var computedFields = response.Inference.Result.ComputedFields;
            Assert.NotNull(computedFields);
            Assert.Equal(5, computedFields.Count);
            Assert.True((bool)computedFields["is_adult"].SimpleField.Value);
            Assert.Equal("123 ANY STREET, TORONTO, ON, MOM OMO, Canada", computedFields["complete_address"].SimpleField.Value);
            Assert.Equal(-924.0, computedFields["days_valid"].SimpleField.Value);
            Assert.Equal(2, computedFields["given_names_list"].ListField.Items.Count);

            var holder = computedFields["holder"].ObjectField;
            Assert.NotNull(holder);
            Assert.Equal(2, holder.ListFields["given_names"].Items.Count);
            Assert.Equal("JANE", holder.ListFields["given_names"].Items[0].SimpleField.Value);
            Assert.Equal("DOE", holder.SimpleFields["surnames"].Value);
            Assert.Equal("1975-11-20", holder.SimpleFields["date_of_birth"].Value);
            Assert.Equal(51.0, holder.Fields["age"].SimpleField.Value);
            Assert.Equal(51.0, holder.SimpleFields["age"].Value);
            Assert.Equal("TORONTO", holder.ObjectFields["details"].SimpleFields["city"].Value);

            var rstOutput = File.ReadAllText(
                Constants.V2ProductPath + "extraction/postprocessing/response_all_filled.rst");
            Assert.Equal(
                UnitTestBase.NormalizeLineEndings(rstOutput),
                UnitTestBase.NormalizeLineEndings(response.Inference.ToString())
            );
        }

        [Fact]
        public void Postprocessing_WhenOneError_ExposesErrorDetails()
        {
            var response = LoadResponse("extraction/postprocessing/response_errors.json");
            AssertInferenceResponse(response);

            var result = response.Inference.Result;
            Assert.NotNull(result.ComputedFields);
            Assert.Equal(5, result.ComputedFields.Count);

            var errorField = result.ComputedFields["complete_address"];
            Assert.Null(errorField.SimpleField.Value);
            Assert.NotNull(errorField.Error);
            Assert.True(errorField.HasError);
            Assert.Equal("POSTPROC-001", errorField.Error.Code);
            Assert.Equal("Postprocessing Input Error", errorField.Error.Title);
            Assert.Contains("no populated components", errorField.Error.Detail);

            var holderField = result.ComputedFields["holder"];
            Assert.NotNull(holderField.ObjectField);
            Assert.Null(holderField.SimpleField);
            Assert.Null(holderField.ListField);
            Assert.NotNull(holderField.ObjectField.Fields);
            Assert.Empty(holderField.ObjectField.Fields);
            Assert.NotNull(holderField.Error);
            Assert.True(holderField.HasError);
            Assert.Equal("POSTPROC-002", holderField.Error.Code);
            Assert.Equal("Postprocessing Execution Error", holderField.Error.Title);
            Assert.Contains("compute object", holderField.Error.Detail);
            Assert.Same(holderField.Error, holderField.ObjectField.Error);
        }

        private static ExtractionResponse LoadResponse(string path)
        {
            var localResponse = new LocalResponse(
                File.ReadAllText(Constants.V2ProductPath + path));
            return localResponse.DeserializeResponse<ExtractionResponse>();
        }

        private void AssertInferenceResponse(ExtractionResponse response)
        {
            Assert.NotNull(response.Inference);
            Assert.NotNull(response.Inference.Id);
            Assert.NotNull(response.Inference.File);
            Assert.NotNull(response.Inference.Result);
            Assert.NotNull(response.Inference.ActiveOptions);
        }
    }
}
