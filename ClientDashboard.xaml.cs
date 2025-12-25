using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace SecureSystem
{
    public partial class ClientDashboard : Page
    {
        public ClientDashboard()
        {
            InitializeComponent();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Выход из системы...");
            }
        }
    }
}