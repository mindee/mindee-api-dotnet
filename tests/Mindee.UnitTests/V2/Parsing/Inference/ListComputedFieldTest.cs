using Mindee.V2.Parsing.Inference.Postprocessing;

namespace Mindee.UnitTests.V2.Parsing.Inference
{
    /// <summary>
    /// Tests for nested rendering of <see cref="ListComputedField" />.
    /// </summary>
    [Trait("Category", "V2")]
    [Trait("Category", "ListComputedField")]
    public class ListComputedFieldTest
    {
        private static DynamicComputedField Simple(dynamic value)
        {
            return new DynamicComputedField(
                ComputedFieldType.Simple,
                new SimpleComputedField(value),
                null,
                null);
        }

        /// <summary>
        /// Object item properties must align with the bullet's content, not the bullet itself.
        /// </summary>
        [Fact(DisplayName = "object item properties must align with the bullet's content, not the bullet itself")]
        public void ToString_ListOfObjectWithTwoProperties_MustAlignUnderBulletContent()
        {
            var objectFields = new ComputedFields
            {
                { "subfield_1", Simple("value1") },
                { "subfield_2", Simple("value2") }
            };
            var objectItem = new ObjectComputedField(objectFields, null);

            var listField = new ListComputedField(
                new System.Collections.Generic.List<DynamicComputedField>
                {
                    new(ComputedFieldType.Object, null, null, objectItem)
                },
                null);

            var topLevel = new ComputedFields
            {
                { "my_list", new DynamicComputedField(ComputedFieldType.List, null, listField, null) }
            };

            var result = topLevel.ToString();

            Assert.Equal(
                ":my_list:\n  * :subfield_1: value1\n    :subfield_2: value2",
                UnitTestBase.NormalizeLineEndings(result)
            );
        }

        /// <summary>
        /// Nested list items must render deeper than their parent bullets, not as siblings.
        /// </summary>
        [Fact(DisplayName = "nested list items must render deeper than their parent bullets, not as siblings")]
        public void ToString_ListOfList_MustIndentNestedBulletsDeeperThanParent()
        {
            var nestedList = new ListComputedField(
                new System.Collections.Generic.List<DynamicComputedField> { Simple("a"), Simple("b") },
                null);

            var outerList = new ListComputedField(
                new System.Collections.Generic.List<DynamicComputedField>
                {
                    new(ComputedFieldType.List, null, nestedList, null)
                },
                null);

            var topLevel = new ComputedFields
            {
                { "my_list", new DynamicComputedField(ComputedFieldType.List, null, outerList, null) }
            };

            var result = topLevel.ToString();

            Assert.Equal(
                ":my_list:\n  *\n    * a\n    * b",
                UnitTestBase.NormalizeLineEndings(result)
            );
        }
    }
}
