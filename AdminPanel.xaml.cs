using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SecureSystem
{
    public partial class AdminPanel : Page
    {
        private SecureSystemDBEntities1 _db;

        public AdminPanel()
        {
            InitializeComponent();
            _db = new SecureSystemDBEntities1();
            RefreshData();
        }

        private void RefreshData()
        {
            var roles = _db.Roles.ToList();

            NewRole.ItemsSource = roles;
            ColRole.ItemsSource = roles;

            GridUsers.ItemsSource = _db.Users.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string l = NewLogin.Text.Trim();
            string p = NewPass.Text.Trim();

            if (string.IsNullOrEmpty(l) || string.IsNullOrEmpty(p) || NewRole.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля (Логин, Пароль, Роль)");
                return;
            }

            if (_db.Users.Any(u => u.Username == l))
            {
                MessageBox.Show("Такой логин уже занят!");
                return;
            }

            Users newUser = new Users
            {
                Username = l,
                PasswordHash = p,
                RoleId = (int)NewRole.SelectedValue,
                IsBlocked = false,
                FailedAttempts = 0
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();
            RefreshData();

            NewLogin.Clear();
            NewPass.Clear();
            MessageBox.Show("Пользователь создан.");
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _db.SaveChanges();
                MessageBox.Show("Данные таблицы сохранены.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _db = new SecureSystemDBEntities1();
            RefreshData();
        }
    }
}