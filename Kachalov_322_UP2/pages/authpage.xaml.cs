using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kachalov_322_UP2.pages
{
    /// <summary>
    /// Логика взаимодействия для authpage.xaml
    /// </summary>
    public partial class authpage : Page
    {
        private User currentUser;
        public authpage()
        {
            InitializeComponent();
        }

        private void buttonauth_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(logintextbox.Text) || string.IsNullOrEmpty(passwordbox.Password))
            {
                MessageBox.Show("Введите логин или пароль", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new Entities())
            {
                var user = db.Users.AsNoTracking().FirstOrDefault(u => u.user_login == logintextbox.Text && u.user_password == passwordbox.Password);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с такими данными не найден", "Ошибка авторизации",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Успешный вход!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new pages.userpage(user));
                }
            }
        }
    }
}
