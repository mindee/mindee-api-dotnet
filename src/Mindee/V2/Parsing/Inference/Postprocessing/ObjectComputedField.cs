using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mindee.Parsing;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Holds a dictionary of sub-fields.
    /// </summary>
    public class ObjectComputedField : BaseComputedField
    {
        /// <summary>
        /// Dictionary of sub-fields. Can be null if an error occurred.
        /// </summary>
        [JsonPropertyName("fields")]
        public Dictionary<string, dynamic> Fields { get; set; } = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectComputedField" /> class.
        /// </summary>
        /// <param name="fields">Sub-fields dictionary.</param>
        /// <param name="error">Optional error.</param>
        public ObjectComputedField(Dictionary<string, dynamic> fields = null, PostprocessingError error = null)
            : base(error)
        {
            Fields = fields ?? new();
        }

        /// <summary>
        /// Retrieves a sub-field value converted to the specified type.
        /// </summary>
        /// <typeparam name="T">Expected type of the value.</typeparam>
        /// <param name="key">Field name.</param>
        /// <returns>Value of type T or default.</returns>
        public T GetValue<T>(string key)
        {
            if (!Fields.TryGetValue(key, out var val) || val == null)
            {
                return default;
            }

            if (val is T typed)
            {
                return typed;
            }

            if (val is JsonElement jsonElement)
            {
                return JsonSerializer.Deserialize<T>(jsonElement.GetRawText());
            }

            if (val is IConvertible && typeof(T).IsPrimitive)
            {
                try
                {
                    return (T)Convert.ChangeType(val, typeof(T));
                }
                catch
                {
                    return default;
                }
            }

            return default;
        }

        /// <summary>
        /// Formatted string representation of the object computed field.
        /// </summary>
        public override string ToString()
        {
            var builder = new StringBuilder();
            foreach (var field in Fields)
            {
                string valueStr;
                if (field.Value is not string && field.Value is IEnumerable enumerable)
                {
                    var items = new List<string>();
                    foreach (var item in enumerable)
                    {
                        items.Add(item?.ToString() ?? string.Empty);
                    }
                    valueStr = items.Count > 0 ? $"\n    * {string.Join("\n    * ", items)}" : string.Empty;
                    builder.AppendLine($"  :{field.Key}:{valueStr}");
                }
                else
                {
                    valueStr = SummaryHelper.FormatDynamic(field.Value);
                    builder.AppendLine($"  :{field.Key}: {valueStr}");
                }
            }

            return builder.ToString().TrimEnd();
        }
    }
}
