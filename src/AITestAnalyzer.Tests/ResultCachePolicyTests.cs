using AITestAnalyzer.Config;
using AITestAnalyzer.Infrastructure;
using FluentAssertions;
using Xunit;

namespace AITestAnalyzer.Tests
{
    public class ResultCachePolicyTests
    {
        [Theory]
        [InlineData("ERROR: OpenAI API call failed after 3 retries for test 'TC-001'.")]
        [InlineData("ERROR: Could not parse AI response")]
        [InlineData("ERROR: Failed to process row 5 — boom")]
        public void IsCacheable_ErrorResult_ReturnsFalse(string result)
        {
            ResultCachePolicy.IsCacheable(result).Should().BeFalse();
        }

        [Fact]
        public void IsCacheable_UsesTheSharedErrorPrefixConstant()
        {
            string result = $"{Constants.RESULT_ERROR_PREFIX} something went wrong";

            ResultCachePolicy.IsCacheable(result).Should().BeFalse();
        }

        [Theory]
        [InlineData("GOOD")]
        [InlineData("Steps are vague; add expected values.")]
        [InlineData("❌ Task priority validation missing (TM-03) - add a step")]
        [InlineData("")] // BA mode: empty feedback means the test is complete
        public void IsCacheable_RealResult_ReturnsTrue(string result)
        {
            ResultCachePolicy.IsCacheable(result).Should().BeTrue();
        }

        [Fact]
        public void IsCacheable_Null_ReturnsFalse()
        {
            ResultCachePolicy.IsCacheable(null).Should().BeFalse();
        }
    }
}
