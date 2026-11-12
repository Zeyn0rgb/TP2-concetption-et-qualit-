using System.Windows;
using System.Windows.Controls;

namespace Taxiturne.Utils
{
    public static class PasswordBoxBinding
    {
        public static readonly DependencyProperty MotDePasseLieProperty =
            DependencyProperty.RegisterAttached(
                "MotDePasseLie",
                typeof(string),
                typeof(PasswordBoxBinding),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnMotDePasseLieChanged));

        public static string GetMotDePasseLie(DependencyObject cible)
        {
            return (string)cible.GetValue(MotDePasseLieProperty);
        }

        public static void SetMotDePasseLie(DependencyObject cible, string valeur)
        {
            cible.SetValue(MotDePasseLieProperty, valeur);
        }

        private static void OnMotDePasseLieChanged(DependencyObject cible, DependencyPropertyChangedEventArgs e)
        {
            if (cible is not PasswordBox boiteMotDePasse)
            {
                return;
            }

            boiteMotDePasse.PasswordChanged -= OnMotDePasseChanged;

            string nouveauMotDePasse = (string?)e.NewValue ?? string.Empty;

            if (boiteMotDePasse.Password != nouveauMotDePasse)
            {
                boiteMotDePasse.Password = nouveauMotDePasse;
            }

            boiteMotDePasse.PasswordChanged += OnMotDePasseChanged;
        }

        private static void OnMotDePasseChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox boiteMotDePasse)
            {
                return;
            }

            SetMotDePasseLie(boiteMotDePasse, boiteMotDePasse.Password);
        }
    }
}