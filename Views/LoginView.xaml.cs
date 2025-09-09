using System.Windows;
using System.Windows.Controls;

namespace SalesManagerApp.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
            PasswordBox = (PasswordBox)FindName("PasswordBox");
        }

        // Declare the PasswordBox control from XAML

        private void OnLoginClick(object sender, RoutedEventArgs e)
        {
            // Placeholder for demo: in real app call into ViewModel
            var pwdLen = 0;
            if (PasswordBox != null) pwdLen = PasswordBox.Password?.Length ?? 0;
            MessageBox.Show($"Logging in as: (username) - password length: {pwdLen}");
        }

        private void OnShowPasswordClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (PasswordBox != null && PasswordBox.Visibility == Visibility.Visible)
            {
                // show as plain text by swapping controls
                var tb = new TextBox { Text = PasswordBox.Password ?? string.Empty, Width = PasswordBox.ActualWidth };
                tb.Name = "PlainPasswordBox";
                tb.Margin = PasswordBox.Margin;
                var parent = PasswordBox.Parent as Panel;
                var idx = parent?.Children.IndexOf(PasswordBox) ?? -1;
                if (parent != null && idx >= 0)
                {
                    parent.Children.RemoveAt(idx);
                    parent.Children.Insert(idx, tb);
                }
                if (btn != null) btn.Content = "Hide";
            }
            else
            {
                // find the plain textbox and swap back
                // This is a simple demo toggle - a production implementation should keep references
                var root = this.Content as FrameworkElement;
                var plain = root?.FindName("PlainPasswordBox") as TextBox;
                if (plain != null)
                {
                    var pb = new PasswordBox { Password = plain.Text ?? string.Empty, Width = plain.ActualWidth };
                    var parent = plain.Parent as Panel;
                    var idx = parent?.Children.IndexOf(plain) ?? -1;
                    if (parent != null && idx >= 0)
                    {
                        parent.Children.RemoveAt(idx);
                        parent.Children.Insert(idx, pb);
                    }
                    if (btn != null) btn.Content = "Show";
                }
            }
        }
    }
}
