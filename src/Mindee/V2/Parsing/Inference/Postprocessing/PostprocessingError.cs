using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Represents an error produced during postprocessing execution.
    /// </summary>
    public class PostprocessingError
    {
        /// <summary>
        /// Postprocessing error code.
        /// </summary>
        [JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// Postprocessing error message.
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostprocessingError" /> class.
        /// </summary>
        /// <param name="code">Postprocessing error code.</param>
        /// <param name="message">Postprocessing error message.</param>
        public PostprocessingError(string code = null, string message = null)
        {
            Code = code;
            Message = message;
        }

        /// <summary>
        /// Formatted string representation of the error.
        /// </summary>
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Code))
            {
                return Message ?? string.Empty;
            }

            return $"[{Code}] {Message}";
        }
    }
}
