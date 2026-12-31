namespace AITestAnalyzer.Config
{
    public static class Constants
    {
        // API Configuration
        public const int MAX_RETRIES = 3;
        public const int RETRY_DELAY_MS = 1000;

        // Model Defaults
        public const string DEFAULT_MODEL = "gpt-6-luna";
        public const string DEFAULT_REASONING_EFFORT = "none";

        // GPT-6 Luna standard rates in USD per 1M tokens
        public const double DEFAULT_INPUT_COST_PER_MILLION = 0.10;
        public const double DEFAULT_OUTPUT_COST_PER_MILLION = 0.50;

        // Token Limits
        public const int TOKENS_QA_MODE = 250;
        public const int TOKENS_BA_MODE = 1000;
        public const int TOKENS_REQUIREMENT_EXTRACTION = 4000;
        public const int TOKENS_GEN_MODE = 2000;
        public const int TOKENS_CRITIQUE_MODE = 400;
        public const int TOKENS_REFINE_MODE = 600;

        public const int TOKENS_ARCH_STRUCTURE = 5000;
        public const int TOKENS_ARCH_SECTION = 12000;
        public const int TOKENS_ARCH_INTEGRATION = 8000;


        // Cache Configuration
        public const int CACHE_MAX_AGE_DAYS = 30;

        // UI Configuration
        public const int PROGRESS_BAR_WIDTH = 20;

        //Hash Length
        public const int HASH_LENGTH = 16;
        public const int ESTIMATED_TOKENS_PER_CACHED_TEST = 150;
        // Assumed input share of an estimated token total: the prompt is long, the reply is about one sentence
        public const double ESTIMATED_INPUT_SHARE = 0.8;

        // Expected Excel column headers (case-insensitive match)
        public const string HeaderTestId = "Test ID";
        public const string HeaderFeature = "Feature";
        public const string HeaderScenario = "Scenario";
        public const string HeaderPriority = "Priority";
        public const string HeaderSteps = "Steps";

        // Result values
        public const string RESULT_GOOD = "GOOD";
        public const string RESULT_ERROR_PREFIX = "ERROR:";
        public const string NO_COVERAGE = "None";

        // GEN Mode critique actions
        public const string CRITIQUE_KEEP = "KEEP";
        public const string CRITIQUE_REVISE = "REVISE";
        public const string CRITIQUE_DROP = "DROP";

        // GEN Mode configuration
        public const int GEN_DEFAULT_TEST_COUNT = 10;
        public const int GEN_MAX_PASSES = 3;
        public const string GEN_CACHE_PREFIX = "gen_";
    }
}
