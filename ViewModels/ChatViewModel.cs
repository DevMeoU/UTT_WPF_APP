using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using SalesManagerApp.Helpers;
using SalesManagerApp.Models;
using SalesManagerApp.Services;

namespace SalesManagerApp.ViewModels
{
    public class ChatMessage
    {
        public string Sender { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class ChatViewModel : BaseViewModel
    {
        private readonly LlmService _llm;
        private readonly ProductService _ps;
        private readonly AuditService _audit;
        private readonly AuthService _auth;

        public ObservableCollection<ChatMessage> Messages { get; } = new();
        public string InputText { get; set; } = string.Empty;
        public ICommand SendCommand { get; }

        public ChatViewModel()
        {
            _llm = ServiceLocator.Resolve<LlmService>();
            _ps = ServiceLocator.Resolve<ProductService>();
            _audit = ServiceLocator.Resolve<AuditService>();
            _auth = ServiceLocator.Resolve<AuthService>();
            SendCommand = new RelayCommand(async _ => await SendAsync(), _ => !string.IsNullOrWhiteSpace(InputText));
        }

        private async Task SendAsync()
        {
            var user = _auth.CurrentUser;
            Messages.Add(new ChatMessage { Sender = user?.Username ?? "User", Text = InputText });
            await _audit.LogAsync("AIQuery", "Chat", "n/a", InputText, user?.Id);

            string responseRaw;
            try
            {
                var systemPrompt = "Bạn là trợ lý quản lý bán hàng. Trả về JSON duy nhất với cấu trúc {\"intent\",\"action\",\"params\",\"explain\",\"confidence\"}. \nNếu người dùng muốn CRUD, action có thể là create_product/update_product/delete_product/get_product/list_products. params chứa object tương ứng.";
                var fullPrompt = systemPrompt + "\nUser: " + InputText;
                responseRaw = await _llm.SendPromptAsync(fullPrompt);
            }
            catch (Exception ex)
            {
                Messages.Add(new ChatMessage { Sender = "AI", Text = $"Error: {ex.Message}" });
                return;
            }

            Messages.Add(new ChatMessage { Sender = "AI", Text = responseRaw });

            if (JsonExtractor.TryExtractLlmResponse(responseRaw, out var parsed) && parsed != null)
            {
                await _audit.LogAsync("AIResponse", "Chat", "n/a", responseRaw, user?.Id);

                if (!string.IsNullOrEmpty(parsed.Action))
                {
                    var action = parsed.Action.ToLowerInvariant();
                    if (action == "list_products" || action == "get_product")
                    {
                        var opts = new ProductQueryOptions();
                        if (parsed.Params.HasValue)
                        {
                            var p = parsed.Params.Value;
                            if (p.TryGetProperty("search", out var s)) opts.Search = s.GetString();
                            if (p.TryGetProperty("brand", out var b)) opts.Brand = b.GetString();
                            if (p.TryGetProperty("category", out var c)) opts.Category = c.GetString();
                        }

                        var (items, total) = await _ps.GetProductsPagedAsync(opts);
                        var text = $"Found {total} products. Top results:\n";
                        foreach (var it in items)
                        {
                            text += $"{it.Code} - {it.Name} ({it.Brand}) Price: {it.Price} Stock: {it.Stock}\n";
                        }
                        Messages.Add(new ChatMessage { Sender = "AI", Text = text });
                    }
                    else if (action == "create_product" || action == "update_product" || action == "delete_product")
                    {
                        JsonElement? param = parsed.Params.HasValue ? parsed.Params.Value : null;
                        var paramText = param.HasValue ? param.Value.ToString() : "{}";
                        var confirmText = $"AI muốn thực hiện {action} với params: {paramText}. Bạn có xác nhận (Yes/No)?";
                        var res = MessageBox.Show(confirmText, "Confirm AI Action", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (res != MessageBoxResult.Yes)
                        {
                            Messages.Add(new ChatMessage { Sender = "System", Text = "Action cancelled by user." });
                            return;
                        }

                        try
                        {
                            if (action == "create_product")
                            {
                                var prod = JsonSerializer.Deserialize<Product>(paramText ?? "{}", new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new Product();
                                await _ps.CreateAsync(prod);
                                await _audit.LogAsync("AI_Create", "Product", prod.Code, $"AI created product {prod.Name}", user?.Id);
                                Messages.Add(new ChatMessage { Sender = "System", Text = $"Product {prod.Name} created." });
                            }
                            else if (action == "update_product")
                            {
                                var prod = JsonSerializer.Deserialize<Product>(paramText ?? "{}", new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new Product();
                                await _ps.UpdateAsync(prod);
                                await _audit.LogAsync("AI_Update", "Product", prod.Code, $"AI updated product {prod.Name}", user?.Id);
                                Messages.Add(new ChatMessage { Sender = "System", Text = $"Product {prod.Name} updated." });
                            }
                            else if (action == "delete_product")
                            {
                                if (param.HasValue && param.Value.TryGetProperty("id", out var idEl) && idEl.TryGetInt32(out var id))
                                {
                                    await _ps.DeleteAsync(id);
                                    await _audit.LogAsync("AI_Delete", "Product", id.ToString(), $"AI deleted product {id}", user?.Id);
                                    Messages.Add(new ChatMessage { Sender = "System", Text = $"Product {id} deleted." });
                                }
                                else
                                {
                                    Messages.Add(new ChatMessage { Sender = "System", Text = "Missing id param for delete." });
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Messages.Add(new ChatMessage { Sender = "AI", Text = $"Error executing action: {ex.Message}" });
                        }
                    }
                }
            }
            else
            {
                Messages.Add(new ChatMessage { Sender = "AI", Text = "Không thể parse JSON từ LLM." });
            }

            InputText = string.Empty;
            RaisePropertyChanged(nameof(InputText));
        }
    }
}
