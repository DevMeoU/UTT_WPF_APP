using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SalesManagerApp.Services
{
    public class ToastMessage
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsClosing { get; set; }
    }

    public class ToastService
    {
        public ObservableCollection<ToastMessage> Messages { get; } = new();
    public TimeSpan DefaultDuration { get; set; } = TimeSpan.FromSeconds(5);

        public void Show(string title, string message)
        {
            var t = new ToastMessage { Title = title, Message = message };
            App.Current.Dispatcher.Invoke(() => Messages.Add(t));
            _ = RemoveAfterDelayAsync(t, DefaultDuration);
        }

        private async Task RemoveAfterDelayAsync(ToastMessage t, TimeSpan delay)
        {
            // mark closing so UI can animate
            await Task.Delay(delay - TimeSpan.FromSeconds(0.4));
            t.IsClosing = true;
            await Task.Delay(TimeSpan.FromSeconds(0.4));
            App.Current.Dispatcher.Invoke(() => Messages.Remove(t));
        }
    }
}
