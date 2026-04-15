using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Laba10Iou
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() => InitializeComponent();

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailBox.Text;
            var pass = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            var db = TeacherContext.GetContext();
            var user = db.Teachers.FirstOrDefault(u => u.Email == email);

            if (user != null && PasswordHelper.VerifyPassword(pass, user.PasswordHash))
            {
                new ProfileWindow(user).Show(); // Передаем пользователя
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный Email или пароль");
            }
        }

        private void RegBtn_Click(object sender, RoutedEventArgs e) => new RegisterWindow().ShowDialog();
        private void ForgotBtn_Click(object sender, RoutedEventArgs e) => new RecoveryWindow().ShowDialog();
    }
}
