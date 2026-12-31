using System.Text.Json;
using AITestAnalyzer.Models;
using FluentAssertions;
using Xunit;

namespace AITestAnalyzer.Tests
{
    public class TokenUsageTests
    {
        [Fact]
        public void EstimateCost_PricesInputAndOutputSeparately()
        {
            var config = new PromptConfig { InputCostPerMillion = 0.10, OutputCostPerMillion = 0.50 };

            config.EstimateCost(new TokenUsage(1_000_000, 0)).Should().BeApproximately(0.10, 1e-9);
            config.EstimateCost(new TokenUsage(0, 1_000_000)).Should().BeApproximately(0.50, 1e-9);
            config.EstimateCost(new TokenUsage(900, 300)).Should().BeApproximately(0.00024, 1e-9);
        }

        [Fact]
        public void Sum_AddsInputAndOutputIndependently()
        {
            var usages = new[] { new TokenUsage(100, 20), new TokenUsage(50, 5) };

            usages.Sum(u => u).Should().Be(new TokenUsage(150, 25));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(153)]
        public void FromEstimatedTotal_KeepsTheTotal(int total)
        {
            TokenUsage.FromEstimatedTotal(total).Total.Should().Be(total);
        }

        [Fact]
        public void GenModeResult_JsonRoundTrip_KeepsRealSplit()
        {
            var original = new GenModeResult { Usage = new TokenUsage(300, 700) };

            var restored = JsonSerializer.Deserialize<GenModeResult>(JsonSerializer.Serialize(original))!;

            restored.Usage.Should().Be(new TokenUsage(300, 700));
        }

        [Fact]
        public void GenModeResult_OldCacheEntryWithoutSplit_KeepsTotalTokens()
        {
            var restored = JsonSerializer.Deserialize<GenModeResult>("{\"TotalTokens\": 1000}")!;

            restored.TotalTokens.Should().Be(1000);
            restored.Usage.Should().Be(new TokenUsage(800, 200));
        }
    }
}
