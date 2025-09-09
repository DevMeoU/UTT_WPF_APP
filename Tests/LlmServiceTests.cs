using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using SalesManagerApp.Services;
using System.Text;

namespace SalesManagerApp.Tests
{
    public class FakeHandler : DelegatingHandler
    {
        private readonly string _response;
        public FakeHandler(string response)
        {
            _response = response;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var msg = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_response, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(msg);
        }
    }

    public class LlmServiceTests
    {
        [Fact]
        public async Task SendPromptHandlesResponse()
        {
            var settings = new SettingsService("test_settings.json");
            settings.SetApiKeyPlain("fake-key");
            settings.Settings.Model = "gpt-4o-mini";
            settings.Settings.Temperature = 0.1;
            settings.Settings.MaxTokens = 100;

            var fakeJson = "{\"choices\":[{\"text\":\"{\\\"intent\\\":\\\"query\\\",\\\"action\\\":\\\"list_products\\\",\\\"params\\\":{},\\\"explain\\\":\\\"ok\\\",\\\"confidence\\\":0.9}\"}]}";
            var handler = new FakeHandler(fakeJson);
            var client = new HttpClient(handler);

            var llm = new LlmService(settings);
            var field = typeof(LlmService).GetField("_http", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field!.SetValue(llm, client);

            var resp = await llm.SendPromptAsync("list products");
            Assert.Contains("list_products", resp);
        }
    }
}
