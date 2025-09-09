using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalesManagerApp.Services.Providers
{
    public class OpenAiProvider : IOpenLlmProvider
    {
        public HttpClient? Client { get; set; }

        public async Task<string> SendAsync(string prompt, string apiKey, string endpoint, string model, double temperature, int maxTokens)
        {
            var http = Client ?? new HttpClient { Timeout = System.TimeSpan.FromSeconds(30) };
            var body = new
            {
                model = model,
                messages = new[] { new { role = "user", content = prompt } },
                temperature = temperature,
                max_tokens = maxTokens
            };
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            var resp = await http.PostAsync(endpoint, content);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsStringAsync();
        }

        public LlmResult? ParseResponse(string rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse)) return null;
            try
            {
                using var doc = JsonDocument.Parse(rawResponse);
                // OpenAI chat completions shape: { choices: [ { message: { content: "..." } } ], ... }
                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var first = choices[0];
                    if (first.TryGetProperty("message", out var message) && message.TryGetProperty("content", out var content))
                    {
                        var text = content.GetString() ?? string.Empty;
                        // try to parse the content as LlmResult JSON
                        try { return JsonSerializer.Deserialize<LlmResult>(text, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); } catch { }
                        // fallback: try to extract JSON object from content
                        var json = SalesManagerApp.Services.LlmService.ExtractFirstJsonObject(text);
                        if (!string.IsNullOrEmpty(json))
                        {
                            try { return JsonSerializer.Deserialize<LlmResult>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); } catch { }
                        }
                        // last-resort: return explanation text
                        return new LlmResult { Intent = "unknown", Action = "none", Explain = text, Confidence = 0 };
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
