using System.Windows.Controls;
using SalesManagerApp.ViewModels;

namespace SalesManagerApp.Views
{
    public partial class ChatView : UserControl
    {
        public ChatView()
        {
            InitializeComponent();
            DataContext = new ChatViewModel();
            // When the DataContext is ChatViewModel, listen for messages collection changes to auto-scroll
            this.Loaded += (s, e) =>
            {
                if (this.DataContext is ChatViewModel vm)
                {
                    vm.Messages.CollectionChanged += (sender, args) =>
                    {
                        // Dispatcher to ensure UI has updated
                        this.Dispatcher.InvokeAsync(() =>
                        {
                            if (FindName("ChatScrollViewer") is ScrollViewer sv)
                            {
                                sv.ScrollToEnd();
                            }
                        });
                    };
                }
            };
        }
    }
}
