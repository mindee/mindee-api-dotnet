using System.Text.Json.Serialization;

namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Represents an error produced during postprocessing execution.
    /// </summary>
    public class PostprocessingError
    {
        /// <summary>
        /// A machine-readable code specific to the occurrence of the problem.
        /// </summary>
        [JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// A human-readable explanation specific to the occurrence of the problem.
        /// </summary>
        [JsonPropertyName("detail")]
        public string Detail { get; set; }

        /// <summary>
        /// A short, human-readable summary of the problem.
        /// </summary>
        [JsonPropertyName("title")]
        public string Title { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostprocessingError" /> class.
        /// </summary>
        /// <param name="code">Machine-readable error code.</param>
        /// <param name="detail">Human-readable explanation of the problem.</param>
        /// <param name="title">Short summary of the problem.</param>
        public PostprocessingError(string code = null, string detail = null, string title = null)
        {
            Code = code;
            Detail = detail;
            Title = title;
        }

        /// <summary>
        /// Formatted string representation of the error.
        /// </summary>
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Code))
            {
                return Detail ?? string.Empty;
            }

            return $"[{Code}] {Title}: {Detail}";
        }
    }
}
