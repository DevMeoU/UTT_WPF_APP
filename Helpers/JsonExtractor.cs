using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SalesManagerApp.Helpers
{
    public class LlmResponse
    {
        [JsonPropertyName("intent")]
        public string? Intent { get; set; }

        [JsonPropertyName("action")]
        public string? Action { get; set; }

        [JsonPropertyName("params")]
        public JsonElement? Params { get; set; }

        [JsonPropertyName("explain")]
        public string? Explain { get; set; }

        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }
    }

    public static class JsonExtractor
    {
        public static T? ExtractJson<T>(string input) where T : class
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            try
            {
                var start = input.IndexOf('{');
                var end = input.LastIndexOf('}');
                if (start >= 0 && end > start)
                {
                    var json = input.Substring(start, end - start + 1);
                    return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch { }
            return null;
        }

        public static bool TryExtractLlmResponse(string text, out LlmResponse? response)
        {
            response = null;
            try
            {
                var start = text.IndexOf('{');
                var end = text.LastIndexOf('}');
                if (start == -1 || end == -1 || end <= start) return false;
                var json = text.Substring(start, end - start + 1);
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                response = JsonSerializer.Deserialize<LlmResponse>(json, opts);
                return response != null;
            }
            catch
            {
                return false;
            }
        }
    }
}
