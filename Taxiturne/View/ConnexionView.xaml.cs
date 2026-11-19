using System.Windows;
using System.Windows.Controls;
using Taxiturne.ViewModel;

namespace Taxiturne.View
{
    /// <summary>
    /// Logique d'interaction pour ConnexionView.xaml
    /// </summary>
    public partial class ConnexionView : UserControl
    {
        public ConnexionView()
        {
            InitializeComponent();
        }
    

        private void MotDePasseChange(object sender, RoutedEventArgs e)
        {
            if (DataContext is ConnexionViewModel viewModel)
            {
                viewModel.MotDePasse = MotDePasseBox.Password;
            }
        }
    }
}
