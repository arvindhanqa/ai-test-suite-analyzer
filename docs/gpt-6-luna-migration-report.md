# GPT-6 Luna Migration Report

**Date:** 2026-12-31
**Branch:** `claude/friendly-faraday-ngtstc`

## Summary

- Every mode (QA, BA, GEN, ARCH) and requirement extraction now defaults to `gpt-6-luna`.
- Requests use the parameters Luna needs. Changing the model name alone was not enough.
- Cost estimates price input and output tokens separately.
- All 94 tests pass (82 unit, 12 integration). **No real OpenAI call has been made yet.**

## Why

`gpt-4o-mini` is retiring. Several third-party sites report that it and `gpt-4.1-mini` (the GEN/ARCH fallback) shut down on 14 January 2027. OpenAI's own page could not be opened from the work environment, so confirm the date there.

## Where the old models were used

| Place | Status |
|-------|--------|
| `PromptConfig.json`, `appsettings.json.sample` | Already on Luna before this work |
| `Program.cs`, `Models/PromptConfig.cs` (fallback models) | Switched, now use `Constants.DEFAULT_MODEL` |
| Code comments, test data | Switched |
| `README.md`, `CONFIGURATION.md` | Switched |
| Old changelog entries, `DONE.md`, v1 prompt docs | Left as a record of what was used then |

## Change 1: Model switch

| Before | After | Reason |
|--------|-------|--------|
| `gpt-4o-mini` / `gpt-4.1-mini` | `gpt-6-luna` | Retirement |
| `max_tokens` | `max_completion_tokens` | Newer OpenAI models reject `max_tokens` |
| No reasoning setting | `reasoning_effort: none` | Luna defaults to `medium`, which does not allow `temperature` and uses up the output limit |
| `Betalgo.OpenAI` 8.7.2 | `Betalgo.Ranul.OpenAI` 9.2.6 | Same library, renamed. The old version cannot set reasoning effort |

`ReasoningEffort` is a new setting in `PromptConfig.json`. The connection test's output limit went from 5 to 16 tokens.

## Change 2: Cost estimates

- `InputCostPerMillion` (0.10) and `OutputCostPerMillion` (0.50) replace `CostPerToken` in `PromptConfig.json`.
- A new `TokenUsage` type carries input and output counts from each API call to the console, Excel, batch and JSON output.
- The JSON export metadata gains `inputTokens` and `outputTokens`.
- GEN results cached before this change still load.

## Testing

| Check | Result |
|-------|--------|
| Unit tests | 82 passed (75 before, 7 new) |
| Integration tests | 12 passed |
| Request format from the new SDK, against a fake server | Correct model, token limit, reasoning effort and temperature |
| Real call to `gpt-6-luna` | **Not done**, no API key was available |

## Known limits

- **Prices are from third-party listings.** Check them against OpenAI's pricing page.
- **Dry-run preview and "cost saved"** assume 80% of tokens are input, because only an estimated total is known. Older cached GEN results use the same split.
- **Some calls are not counted in the cost:** GEN's automatic QA scoring, ARCH's planning step and requirement extraction. This was already the case.
- **The README cost tables** were measured on the old models and are labelled that way.

## To do before merging

1. Change `OpenAI:Model` in your own `appsettings.json` if it still says `gpt-4o-mini`. The file is not in git, and requirement extraction uses it.
2. Clear the cache if you want fresh Luna results. Cached entries do not record which model produced them.
3. Run a small QA analysis and a GEN run with a real API key, and check the output quality.
4. Confirm the shutdown date and prices on OpenAI's site.
