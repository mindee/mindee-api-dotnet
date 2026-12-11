using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Base class for all computed fields.
    /// </summary>
    public abstract class BaseComputedField
    {
        /// <summary>
        /// Error produced during postprocessing, if any.
        /// </summary>
        [JsonPropertyName("error")]
        public PostprocessingError Error { get; set; }

        /// <summary>
        /// Whether this computed field has an error.
        /// </summary>
        [JsonIgnore]
        public bool HasError => Error != null;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseComputedField" /> class.
        /// </summary>
        /// <param name="error">Optional postprocessing error.</param>
        protected BaseComputedField(PostprocessingError error = null)
        {
            Error = error;
        }
    }
}
