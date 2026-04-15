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
    public partial class ProfileWindow : Window
    {
        private Teacher _teacher;

        public ProfileWindow(Teacher teacher)
        {
            InitializeComponent();
            _teacher = teacher;

            // Отображаем ВСЕ поля КРОМЕ пароля
            InfoText.Text = $"Имя: {_teacher.Name}\n" +
                            $"Фамилия: {_teacher.Surname}\n" +
                            $"Дата рождения: {_teacher.BirthDate.ToShortDateString()}\n" +
                            $"Email: {_teacher.Email}\n" +
                            $"Телефон: {_teacher.Phone}\n" +
                            $"Кафедра: {_teacher.Department}\n" +
                            $"Степень: {_teacher.Degree}\n" +
                            $"Начало работы: {_teacher.StartDate.ToShortDateString()}";
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}