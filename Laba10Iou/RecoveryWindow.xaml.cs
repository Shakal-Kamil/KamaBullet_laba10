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
    public partial class RecoveryWindow : Window
    {
        private string? _sentCode;
        private Teacher? _foundUser;

        public RecoveryWindow() => InitializeComponent();

        private void SendBtn_Click(object sender, RoutedEventArgs e)
        {
            var db = TeacherContext.GetContext();
            _foundUser = db.Teachers.FirstOrDefault(u => u.Email == EmailBox.Text);

            if (_foundUser == null)
            {
                MessageBox.Show("Пользователь не найден");
                return;
            }

            _sentCode = new Random().Next(1000, 9999).ToString(); // 4 значный код

            try
            {
                EmailHelper.SendCode(_foundUser.Email, _sentCode);
                MessageBox.Show("Код отправлен на почту");
                SendBtn.IsEnabled = false;
                CodePanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки: {ex.Message}");
            }
        }

        private void ChangeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CodeBox.Text == _sentCode && _foundUser != null)
            {
                _foundUser.PasswordHash = PasswordHelper.HashPassword(NewPassBox.Password);
                TeacherContext.GetContext().SaveChanges();
                MessageBox.Show("Пароль изменен!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный код");
            }
        }
    }
}