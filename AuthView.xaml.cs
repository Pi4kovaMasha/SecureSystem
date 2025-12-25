using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SecureSystem
{
    public partial class AuthView : Page
    {
        private SecureSystemDBEntities1 _context;
        private MainWindow _shell;

        public AuthView(MainWindow shell)
        {
            InitializeComponent();
            _context = new SecureSystemDBEntities1();
            _shell = shell;
            CheckButtonState();
        }

        private void Input_Changed(object sender, RoutedEventArgs e)
        {
            CheckButtonState();
        }

        private void CheckButtonState()
        {
            bool hasLogin = !string.IsNullOrWhiteSpace(TxtLogin.Text);
            bool hasPass = !string.IsNullOrWhiteSpace(TxtPass.Password);
            BtnEnter.IsEnabled = hasLogin && hasPass;
        }

        private void BtnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string pass = TxtPass.Password.Trim();

            if (CaptchaBlock != null && !CaptchaBlock.IsVerified)
            {
                MessageBox.Show("Пожалуйста, соберите картинку (капчу) правильно.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = _context.Users
                .FirstOrDefault(u => u.Username == login);

            if (user == null)
            {
                MessageBox.Show("Пользователь не найден.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (user.IsBlocked == true)
            {
                MessageBox.Show("Аккаунт заблокирован. Свяжитесь с поддержкой.", "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Hand);
                return;
            }

            if (user.PasswordHash != pass)
            {
                user.FailedAttempts = (user.FailedAttempts ?? 0) + 1;
                if (user.FailedAttempts >= 3)
                {
                    user.IsBlocked = true;
                    MessageBox.Show("Превышено число попыток. Аккаунт заблокирован.", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                else
                {
                    MessageBox.Show($"Неверный пароль. Осталось попыток: {3 - user.FailedAttempts}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                _context.SaveChanges();
                return;
            }

            user.FailedAttempts = 0;
            _context.SaveChanges();

            var roleName = _context.Roles.FirstOrDefault(r => r.RoleId == user.RoleId)?.RoleName ?? "Unknown";

            MessageBox.Show($"Добро пожаловать!\nРоль: {roleName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            _shell.NavigateBasedOnRole(roleName);
        }
    }
}