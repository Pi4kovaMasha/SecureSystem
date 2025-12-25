using System.Windows;
using SecureSystem;

namespace SecureSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppFrame.Navigate(new AuthView(this));
        }

        public void NavigateBasedOnRole(string role)
        {
            if (role == "Администратор")
            {
                AppFrame.Navigate(new AdminPanel());
            }
            else if (role == "Пользователь")
            {
                AppFrame.Navigate(new ClientDashboard());
            }
            else
            {
                MessageBox.Show($"Роль '{role}' не распознана.", "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}