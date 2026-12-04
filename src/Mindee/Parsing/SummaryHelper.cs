using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Mindee.V1.Parsing.Standard;

namespace Mindee.Parsing
{
    internal static class SummaryHelper
    {
        public static string Clean(string summary)
        {
            var cleanSpace = new Regex(" \n", RegexOptions.Multiline);
            return cleanSpace.Replace(summary, "\n");
        }

        public static string FormatAmount(double? amount)
        {
            return amount == null ? "" : amount.Value.ToString("0.00###", CultureInfo.InvariantCulture);
        }

        public static string FormatAmount(decimal? amount)
        {
            return amount == null ? "" : amount.Value.ToString("0.00###", CultureInfo.InvariantCulture);
        }

        public static string FormatString(string str)
        {
            return (str ?? "").Replace("\n", "\\n").Replace("\t", "\\t").Replace("\r", "\\r");
        }

        public static string FormatBool(bool? value)
        {
            return value.ToString();
        }

        public static string FormatDynamic(dynamic value)
        {
            return value switch
            {
                double d => d % 1 == 0
                    ? d.ToString("0.0", CultureInfo.InvariantCulture)
                    : d.ToString(CultureInfo.InvariantCulture),

                bool b => b ? "True" : "False",

                _ => value?.ToString() ?? string.Empty
            };
        }

        public static string FormatString(string str, int maxLength)
        {
            var strSummary = FormatString(str);
            if (strSummary.Length > maxLength)
            {
                strSummary = strSummary.Substring(0, maxLength - 3) + "...";
            }

            return strSummary;
        }

        /// <summary>
        ///     Format an rST table line separator.
        /// </summary>
        public static string LineSeparator(int[] columnSizes, char str)
        {
            var outStr = new StringBuilder("+");

            foreach (var size in columnSizes)
            {
                outStr.Append(new string(str, size) + "+");
            }

            outStr.Append('\n');
            return outStr.ToString();
        }

        public static string ArrayToString<T>(List<T> lineItems, int[] columnSizes)
            where T : LineItemField, new()
        {
            var outStr = new StringBuilder();
            foreach (var lineItem in lineItems)
            {
                outStr.Append("  " + lineItem.ToTableLine() + '\n');
                outStr.Append("  " + LineSeparator(columnSizes, '-'));
            }

            return outStr.ToString();
        }
    }
}
