using AITestAnalyzer.Config;

namespace AITestAnalyzer.Models
{
    public class PromptConfig
    {
        public int MaxTokens { get; set; }
        public string Model { get; set; } = "";
        public double Temperature { get; set; }

        /// <summary>
        /// Reasoning effort sent with every request. Keep "none" for GPT-6 Luna: its default
        /// ("medium") does not allow Temperature, and reasoning tokens would use up the output caps.
        /// </summary>
        public string ReasoningEffort { get; set; } = Constants.DEFAULT_REASONING_EFFORT;

        public string SystemMessage { get; set; } = "";
        public string UserTemplate { get; set; } = "";
        public double CostPerToken { get; set; }

        /// <summary>
        /// OpenAI model used for GEN Mode (generate, critique, refine passes).
        /// QA and BA modes use Model instead.
        /// </summary>
        public string GenModel { get; set; } = Constants.DEFAULT_MODEL;

        /// <summary>
        /// System message for the GENERATE pass.
        /// Instructs the model to produce pipe-delimited test cases from requirements.
        /// Format: TC-GEN-001|Feature|Scenario|Priority|Steps|ExpectedResult
        /// </summary>
        public string GenSystemMessage { get; set; } = "";

        /// <summary>
        /// User message template for the GENERATE pass.
        /// Placeholders: {targetCount}, {requirementsMarkdown}
        /// </summary>
        public string GenUserTemplate { get; set; } = "";

        /// <summary>
        /// System message for the CRITIQUE pass.
        /// Instructs the model to review generated test cases and output
        /// pipe-delimited critique: TC-GEN-001|KEEP|No issues
        /// Action values: KEEP, REVISE, DROP
        /// </summary>
        public string CritiqueSystemMessage { get; set; } = "";

        /// <summary>
        /// User message template for the CRITIQUE pass.
        /// Placeholders: {requirementsMarkdown}, {testCases}
        /// </summary>
        public string CritiqueUserTemplate { get; set; } = "";

        /// <summary>
        /// System message for the REFINE pass.
        /// Instructs the model to apply critique feedback — drop DROP items,
        /// revise REVISE items, keep KEEP items unchanged.
        /// Output format identical to GENERATE pass.
        /// </summary>
        public string RefineSystemMessage { get; set; } = "";
        /// <summary>
        /// User message template for the REFINE pass.
        /// Placeholders: {testCases}, {critiqueResults}
        /// </summary>
        public string RefineUserTemplate { get; set; } = "";

        public string ArchStructureSystemPrompt { get; set; } = string.Empty;
        public string ArchGenSystemPrompt { get; set; } = string.Empty;

        public string ArchGenUserTemplate { get; set; } = string.Empty;

        public string ArchIntegrationSystemPrompt { get; set; } = string.Empty;

        public string ArchIntegrationUserTemplate { get; set; } = string.Empty;
    }
}
