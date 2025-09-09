using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalesManagerApp.Services.Providers
{
    public class OpenRouterProvider : IOpenLlmProvider
    {
        public HttpClient? Client { get; set; }

        public async Task<string> SendAsync(string prompt, string apiKey, string endpoint, string model, double temperature, int maxTokens)
        {
            var http = Client ?? new HttpClient { Timeout = System.TimeSpan.FromSeconds(30) };
            var requestBody = new { model = model, prompt = prompt, temperature = temperature, max_tokens = maxTokens };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            var resp = await http.PostAsync(endpoint, content);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsStringAsync();
        }

        public LlmResult? ParseResponse(string rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse)) return null;
            // OpenRouter often returns a top-level 'text' or an array of 'choices' similar to OpenAI
            try
            {
                using var doc = JsonDocument.Parse(rawResponse);
                if (doc.RootElement.TryGetProperty("text", out var textProp))
                {
                    var text = textProp.GetString() ?? string.Empty;
                    try { return JsonSerializer.Deserialize<LlmResult>(text, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); } catch { }
                    var json = SalesManagerApp.Services.LlmService.ExtractFirstJsonObject(text);
                    if (!string.IsNullOrEmpty(json))
                        try { return JsonSerializer.Deserialize<LlmResult>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); } catch { }
                    return new LlmResult { Intent = "unknown", Action = "none", Explain = text, Confidence = 0 };
                }

                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var first = choices[0];
                    if (first.TryGetProperty("text", out var t))
                    {
                        var text = t.GetString() ?? string.Empty;
                        try { return JsonSerializer.Deserialize<LlmResult>(text, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); } catch { }
                        var json = SalesManagerApp.Services.LlmService.ExtractFirstJsonObject(text);
                        if (!string.IsNullOrEmpty(json))
                            try { return JsonSerializer.Deserialize<LlmResult>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); } catch { }
                        return new LlmResult { Intent = "unknown", Action = "none", Explain = text, Confidence = 0 };
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
