using System;
using System.Windows;
using System.Windows.Controls;

namespace MES.DeskApp.Utils
{
    public class PasswordUtil
    {
        public static string GetPassword(DependencyObject obj)
        {
            return (string)obj.GetValue(PasswordProperty);
        }

        public static void SetPassword(DependencyObject obj, string value)
        {
            obj.SetValue(PasswordProperty, value);
        }

        // Using a DependencyProperty as the backing store for Password.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordUtil), new PropertyMetadata("", OnPropertyChanged));

        private static bool _isUpdating;
        private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not PasswordBox passwordBox) return;

            // VM → PasswordBox（绑定源变更，同步到控件）
            if (!_isUpdating)
            {
                passwordBox.PasswordChanged -= OnPasswordBoxChanged;
                passwordBox.Password = e.NewValue as string ?? string.Empty;
                passwordBox.PasswordChanged += OnPasswordBoxChanged;
            }
        }

        private static void OnPasswordBoxChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox) return;

            // PasswordBox → VM（用户输入，同步到附加属性）
            _isUpdating = true;
            SetPassword(passwordBox, passwordBox.Password);
            _isUpdating = false;
        }
    }
}
