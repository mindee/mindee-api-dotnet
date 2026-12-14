using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Holds a list of computed items.
    /// </summary>
    public class ListComputedField : BaseComputedField
    {
        private List<SimpleComputedField> _simpleItems;
        private List<ObjectComputedField> _objectItems;

        /// <summary>
        /// List of computed items.
        /// </summary>
        [JsonPropertyName("items")]
        public List<DynamicComputedField> Items { get; set; } = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="ListComputedField" /> class.
        /// </summary>
        /// <param name="items">List of computed items.</param>
        /// <param name="error">Optional error.</param>
        public ListComputedField(List<DynamicComputedField> items = null, PostprocessingError error = null)
            : base(error)
        {
            Items = items ?? [];
        }

        /// <summary>
        /// List of simple computed items.
        /// </summary>
        public List<SimpleComputedField> SimpleItems
        {
            get
            {
                if (_simpleItems != null)
                {
                    return _simpleItems;
                }

                _simpleItems = Items
                    .Where(i => i.SimpleField != null)
                    .Select(i => i.SimpleField)
                    .ToList();
                return _simpleItems;
            }
        }

        /// <summary>
        /// List of object computed items.
        /// </summary>
        public List<ObjectComputedField> ObjectItems
        {
            get
            {
                if (_objectItems != null)
                {
                    return _objectItems;
                }

                _objectItems = Items
                    .Where(i => i.ObjectField != null)
                    .Select(i => i.ObjectField)
                    .ToList();
                return _objectItems;
            }
        }

        /// <summary>
        /// String representation of the list computed field.
        /// </summary>
        public override string ToString()
        {
            return ToString(0);
        }

        /// <summary>
        /// String representation of the list computed field, indented relative to its parent context.
        /// </summary>
        /// <param name="indent">Indent level of the parent context (each level equals two spaces).</param>
        public string ToString(int indent)
        {
            if (Items == null || Items.Count == 0)
            {
                return "\n";
            }

            var separator = $"\n{new string(' ', System.Math.Max(0, (indent + 1) * 2))}* ";
            var builder = new StringBuilder();

            foreach (var item in Items)
            {
                builder.Append(separator);

                if (item != null && item.Type == ComputedFieldType.Object && item.ObjectField != null)
                {
                    builder.Append(item.ObjectField.ToStringFromList(indent + 1));
                }
                else if (item != null && item.Type == ComputedFieldType.List && item.ListField != null)
                {
                    builder.Append(item.ListField.ToString(indent + 1));
                }
                else
                {
                    builder.Append(item);
                }
            }

            return builder.ToString();
        }
    }
}
