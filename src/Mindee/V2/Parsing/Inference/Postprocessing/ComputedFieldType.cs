namespace Mindee.V2.Parsing.Inference.Postprocessing
{
    /// <summary>
    /// Type of computed field.
    /// </summary>
    public enum ComputedFieldType
    {
        /// <summary>
        /// Simple field holding a primitive value.
        /// </summary>
        Simple,

        /// <summary>
        /// List field holding a collection of computed items.
        /// </summary>
        List,

        /// <summary>
        /// Object field holding key-value dictionary fields.
        /// </summary>
        Object
    }
}
