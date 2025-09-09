using System.Net.Http;
using System.Threading.Tasks;
using SalesManagerApp.Services;

namespace SalesManagerApp.Services.Providers
{
    public interface IOpenLlmProvider
    {
        HttpClient? Client { get; set; }
        Task<string> SendAsync(string prompt, string apiKey, string endpoint, string model, double temperature, int maxTokens);
        /// <summary>
        /// Convert a raw provider response into the canonical <see cref="LlmResult"/>.
        /// Implementations should be resilient: extract choice text/message, then try to deserialize JSON to LlmResult.
        /// </summary>
        LlmResult? ParseResponse(string rawResponse);
    }
}
