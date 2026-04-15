using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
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
    public partial class RegisterWindow : Window
    {
        public RegisterWindow() => InitializeComponent();

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(EmailBox.Text) || PassBox.Password.Length < 6)
            {
                MessageBox.Show("Заполните все поля. Пароль мин. 6 символов.");
                return;
            }

            if (!Regex.IsMatch(EmailBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Некорректный Email");
                return;
            }

            var db = TeacherContext.GetContext();
            if (db.Teachers.Any(u => u.Email == EmailBox.Text))
            {
                MessageBox.Show("Такой Email уже зарегистрирован");
                return;
            }

            // Создание пользователя
            var teacher = new Teacher
            {
                Name = NameBox.Text,
                Surname = SurnameBox.Text,
                Email = EmailBox.Text,
                PasswordHash = PasswordHelper.HashPassword(PassBox.Password), // ХЕШИРОВАНИЕ
                Phone = PhoneBox.Text,
                Department = DeptBox.Text,
                Degree = DegreeBox.Text,
                BirthDate = BirthPicker.SelectedDate ?? DateTime.Now,
                StartDate = StartPicker.SelectedDate ?? DateTime.Now
            };

            db.Teachers.Add(teacher);
            db.SaveChanges();

            MessageBox.Show("Успешно!");
            this.Close();
        }
    }
}