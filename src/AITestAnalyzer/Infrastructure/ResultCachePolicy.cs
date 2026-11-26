using AITestAnalyzer.Config;

namespace AITestAnalyzer.Infrastructure
{
    /// <summary>
    /// Decides whether an AI analysis result may be written to the cache.
    /// Failed API calls come back as strings starting with the error prefix
    /// and must never be cached, or they are replayed as "free" cache hits.
    /// </summary>
    public static class ResultCachePolicy
    {
        /// <summary>
        /// Returns true when the result is a real analysis, false when it is null
        /// or an error string. An empty string is cacheable: in BA mode it means
        /// "no gaps found" (FEEDBACK: COMPLETE).
        /// </summary>
        /// <param name="result">The quality/feedback string returned by the analyzer.</param>
        public static bool IsCacheable(string? result)
        {
            if (result is null)
                return false;

            return !result.StartsWith(Constants.RESULT_ERROR_PREFIX, StringComparison.Ordinal);
        }
    }
}
