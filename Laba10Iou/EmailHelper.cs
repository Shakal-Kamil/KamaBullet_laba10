using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Laba10Iou
{
    public static class EmailHelper
    {
        // ⚠️ ВПИШИ СЮДА СВОИ ДАННЫЕ ОТ MAIL.RU (Пароль для внешних приложений!)
        const string SmtpHost = "smtp.mail.ru";
        const int SmtpPort = 587;
        const string SenderEmail = "kamil.sharafutdinov.08@mail.ru";
        const string SenderPass = "0aeQNRSit1gZRk5L6K2Z";

        public static void SendCode(string toEmail, string code)
        {
            var mail = new MailMessage();
            mail.From = new MailAddress(SenderEmail, "Кафедра ИТ");
            mail.To.Add(new MailAddress(toEmail));
            mail.Subject = "Код восстановления пароля";
            mail.IsBodyHtml = true;
            mail.BodyEncoding = Encoding.UTF8;
            mail.Body = $"<h2>Ваш код подтверждения:</h2><p style='font-size:20px; color:blue;'><b>{code}</b></p>";

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(SenderEmail, SenderPass)
            };

            client.Send(mail);
        }
    }
}