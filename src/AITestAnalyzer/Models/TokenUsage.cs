using System.Text.Json.Serialization;
using AITestAnalyzer.Config;

namespace AITestAnalyzer.Models
{
    /// <summary>
    /// Input and output tokens used by one or more API calls.
    /// Kept separate because OpenAI prices them differently.
    /// </summary>
    public readonly record struct TokenUsage(int Input, int Output)
    {
        [JsonIgnore]
        public int Total => Input + Output;

        public static TokenUsage operator +(TokenUsage a, TokenUsage b) =>
            new(a.Input + b.Input, a.Output + b.Output);

        /// <summary>
        /// Splits a total into input and output using an assumed ratio.
        /// Only for estimates where the real split is not known.
        /// </summary>
        public static TokenUsage FromEstimatedTotal(int total)
        {
            int input = (int)Math.Round(total * Constants.ESTIMATED_INPUT_SHARE);
            return new(input, total - input);
        }
    }

    public static class TokenUsageExtensions
    {
        public static TokenUsage Sum<T>(this IEnumerable<T> source, Func<T, TokenUsage> selector) =>
            source.Aggregate(default(TokenUsage), (sum, item) => sum + selector(item));
    }
}
