using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalesManagerApp.Services
{
    public class LlmResult
    {
        public string Intent { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public JsonElement Params { get; set; }
        public string Explain { get; set; } = string.Empty;
        public double Confidence { get; set; }
    }

    public class LlmService
    {
        private readonly SettingsService _settings;
    private readonly HttpClient _http;
    private readonly SalesManagerApp.Services.Providers.IOpenLlmProvider _providerAdapter;

        public LlmService(SettingsService settings)
        {
            _settings = settings;
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            // choose provider adapter
            var p = _settings.Settings?.Provider ?? "OpenRouter";
            _providerAdapter = p switch
            {
                "OpenAI" => new Services.Providers.OpenAiProvider(),
                "Azure" => new Services.Providers.AzureOpenAiProvider(),
                _ => new Services.Providers.OpenRouterProvider(),
            };
            // wire client instance so tests can swap _http
            _providerAdapter.Client = _http;
        }

        /// <summary>
        /// Ask the LLM for a structured response. If an API key is not configured, returns a local sample LlmResult.
        /// If an API key exists, sends the prompt to the configured provider and attempts to parse a JSON LlmResult from the reply.
        /// </summary>
        public async Task<LlmResult> AskAsync(string prompt)
        {
            var apiKey = _settings.GetApiKeyPlain();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                // Fallback sample result for offline/dev mode
                var sample = "{ \"intent\": \"query\", \"action\": \"get_stock\", \"params\": { \"sku\": \"FG-001\" }, \"explain\": \"Fetch stock for SKU FG-001\", \"confidence\": 0.92 }";
                var parsed = JsonSerializer.Deserialize<LlmResult>(sample, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return parsed ?? new LlmResult { Intent = "unknown", Action = "none", Explain = "No response", Confidence = 0 };
            }

            // Send to remote provider
            var reply = await SendPromptAsync(prompt);

            // Try provider-specific parsing first
            try
            {
                var parsedFromProvider = _providerAdapter.ParseResponse(reply);
                if (parsedFromProvider != null) return parsedFromProvider;
            }
            catch { }

            // Try to deserialize entire reply as a direct LlmResult
            try
            {
                var parsed = JsonSerializer.Deserialize<LlmResult>(reply, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (parsed != null) return parsed;
            }
            catch { }

            // Try to extract first JSON object in the reply
            var json = ExtractFirstJsonObject(reply);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<LlmResult>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (parsed != null) return parsed;
                }
                catch { }
            }

            return new LlmResult { Intent = "unknown", Action = "none", Explain = reply ?? string.Empty, Confidence = 0 };
        }

        public async Task<string> SendPromptAsync(string prompt)
        {
            var apiKey = _settings.GetApiKeyPlain();
            if (string.IsNullOrWhiteSpace(apiKey)) throw new InvalidOperationException("API key not set");

            var model = _settings.Settings?.Model ?? "gpt-4o-mini";
            var temperature = _settings.Settings?.Temperature ?? 0.7;
            var maxTokens = _settings.Settings?.MaxTokens ?? 512;

            // default endpoint compatible with OpenRouter/OpenAI chat completions
            var endpoint = _settings.Settings is { } ? (_settings.Settings as dynamic).Endpoint as string : null;
            if (string.IsNullOrEmpty(endpoint)) endpoint = "https://api.openrouter.ai/v1/chat/completions";

            var requestBody = new
            {
                model = model,
                prompt = prompt,
                temperature = temperature,
                max_tokens = maxTokens
            };

            // ensure adapter uses current HttpClient (tests swap _http after construction)
            try { _providerAdapter.Client = _http; } catch { }
            var text = await _providerAdapter.SendAsync(prompt, apiKey, endpoint, model, temperature, maxTokens);
            return text;
        }

    public static string? ExtractFirstJsonObject(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            var first = input.IndexOf('{');
            var last = input.LastIndexOf('}');
            if (first >= 0 && last > first)
            {
                return input.Substring(first, last - first + 1);
            }
            return null;
        }
    }
}
