using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Holds a dictionary of sub-fields.
    /// </summary>
    public class ObjectComputedField : BaseComputedField
    {
        private Dictionary<string, SimpleComputedField> _simpleFields;
        private Dictionary<string, ListComputedField> _listFields;
        private Dictionary<string, ObjectComputedField> _objectFields;

        /// <summary>
        /// Dictionary of sub-fields. Can be null if an error occurred.
        /// </summary>
        [JsonPropertyName("fields")]
        public ComputedFields Fields { get; set; } = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectComputedField" /> class.
        /// </summary>
        /// <param name="fields">Sub-fields dictionary.</param>
        /// <param name="error">Optional error.</param>
        public ObjectComputedField(ComputedFields fields = null, PostprocessingError error = null)
            : base(error)
        {
            Fields = fields ?? new();
        }

        /// <summary>
        /// Simple sub-fields of the computed field.
        /// </summary>
        public Dictionary<string, SimpleComputedField> SimpleFields
        {
            get
            {
                if (_simpleFields != null)
                {
                    return _simpleFields;
                }

                _simpleFields = new Dictionary<string, SimpleComputedField>();
                foreach (var currentField in Fields)
                {
                    if (currentField.Value.Type == ComputedFieldType.Simple && currentField.Value.SimpleField != null)
                    {
                        _simpleFields.Add(currentField.Key, currentField.Value.SimpleField);
                    }
                }
                return _simpleFields;
            }
        }

        /// <summary>
        /// List sub-fields of the computed field.
        /// </summary>
        public Dictionary<string, ListComputedField> ListFields
        {
            get
            {
                if (_listFields != null)
                {
                    return _listFields;
                }

                _listFields = new Dictionary<string, ListComputedField>();
                foreach (var currentField in Fields)
                {
                    if (currentField.Value.Type == ComputedFieldType.List && currentField.Value.ListField != null)
                    {
                        _listFields.Add(currentField.Key, currentField.Value.ListField);
                    }
                }
                return _listFields;
            }
        }

        /// <summary>
        /// Object sub-fields of the computed field.
        /// </summary>
        public Dictionary<string, ObjectComputedField> ObjectFields
        {
            get
            {
                if (_objectFields != null)
                {
                    return _objectFields;
                }

                _objectFields = new Dictionary<string, ObjectComputedField>();
                foreach (var currentField in Fields)
                {
                    if (currentField.Value.Type == ComputedFieldType.Object && currentField.Value.ObjectField != null)
                    {
                        _objectFields.Add(currentField.Key, currentField.Value.ObjectField);
                    }
                }
                return _objectFields;
            }
        }

        /// <summary>
        /// Formatted string representation of the object computed field.
        /// </summary>
        public override string ToString()
        {
            return ToString(0);
        }

        /// <summary>
        /// Formatted string representation of the object computed field, indented relative to its parent context.
        /// </summary>
        /// <param name="indent">Indent level of the parent context (each level equals two spaces).</param>
        public string ToString(int indent)
        {
            return Fields.ToString(indent + 1);
        }

        /// <summary>
        /// Formatted string representation suitable for embedding directly after a list bullet, where
        /// the bullet marker itself already accounts for one level of visual indentation. Identical to
        /// <see cref="ToString(int)" />, except the leading padding of the first line is stripped so it
        /// doesn't duplicate the indentation already provided by the bullet.
        /// </summary>
        /// <param name="indent">Indent level of the parent context (each level equals two spaces).</param>
        public string ToStringFromList(int indent)
        {
            return Fields.ToString(indent + 1).TrimStart();
        }
    }
}
