using System.Text.Json;
using SalesManagerApp.Services;
using SalesManagerApp.Services.Providers;
using Xunit;

namespace SalesManagerApp.Tests
{
    public class ProviderParsingTests
    {
        [Fact]
        public void OpenAiProvider_ParseResponse_ReturnsLlmResultFromChoices()
        {
            var provider = new OpenAiProvider();
            // simulate OpenAI chat completion payload
            var payload = JsonSerializer.Serialize(new
            {
                choices = new[]
                {
                    new { message = new { content = "{ \"intent\": \"query\", \"action\": \"get_stock\", \"params\": { \"sku\": \"FG-001\" }, \"explain\": \"ok\", \"confidence\": 0.9 }" } }
                }
            });
            var res = provider.ParseResponse(payload);
            Assert.NotNull(res);
            Assert.Equal("query", res!.Intent);
            Assert.Equal("get_stock", res.Action);
        }

        [Fact]
        public void OpenRouterProvider_ParseResponse_HandlesTextField()
        {
            var provider = new OpenRouterProvider();
            var payload = JsonSerializer.Serialize(new { text = "{ \"intent\": \"query\", \"action\": \"list_products\", \"params\": {}, \"explain\": \"ok\", \"confidence\": 0.8 }" });
            var res = provider.ParseResponse(payload);
            Assert.NotNull(res);
            Assert.Equal("query", res!.Intent);
            Assert.Equal("list_products", res.Action);
        }

        [Fact]
        public void AzureOpenAiProvider_ParseResponse_ParsesChoices()
        {
            var provider = new AzureOpenAiProvider();
            var payload = JsonSerializer.Serialize(new
            {
                choices = new[]
                {
                    new { message = new { content = "{ \"intent\": \"cmd\", \"action\": \"delete_product\", \"params\": { \"sku\": \"X-1\" }, \"explain\": \"ok\", \"confidence\": 0.75 }" } }
                }
            });
            var res = provider.ParseResponse(payload);
            Assert.NotNull(res);
            Assert.Equal("cmd", res!.Intent);
            Assert.Equal("delete_product", res.Action);
        }
    }
}
