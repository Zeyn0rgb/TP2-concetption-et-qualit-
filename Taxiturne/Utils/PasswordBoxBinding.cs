using System.Windows;
using System.Windows.Controls;

namespace Taxiturne.Utils
{
    public static class PasswordBoxBinding
    {
        public static readonly DependencyProperty BoundPasswordProperty =
            DependencyProperty.RegisterAttached(
                "BoundPassword",
                typeof(string),
                typeof(PasswordBoxBinding),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBoundPasswordChanged));

        public static string GetBoundPassword(DependencyObject target)
        {
            return (string)target.GetValue(BoundPasswordProperty);
        }

        public static void SetBoundPassword(DependencyObject target, string value)
        {
            target.SetValue(BoundPasswordProperty, value);
        }

        private static void OnBoundPasswordChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            if (target is not PasswordBox passwordBox) return;

            passwordBox.PasswordChanged -= OnPasswordChanged;

            string newPassword = (string?)e.NewValue ?? string.Empty;
            if (passwordBox.Password != newPassword)
            {
                passwordBox.Password = newPassword;
            }

            passwordBox.PasswordChanged += OnPasswordChanged;
        }

        private static void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            var passwordBox = (PasswordBox)sender;
            SetBoundPassword(passwordBox, passwordBox.Password);
        }
    }
}