using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OAIP_11__autorization_
{
    public partial class RecoveryPassForm : Form
    {
        public RecoveryPassForm()
        {
            InitializeComponent();
        }

        private void buttonToSend_Click(object sender, EventArgs e)
        {
            if (textBoxEmail.Text[0] == '@')
            {
                MessageBox.Show("Первый символ не может быть '@'");
                return;
            }
            if (!textBoxEmail.Text.Contains("@"))
            {
                MessageBox.Show("Почта должна содержать символ '@'!");
                return;
            }
            if (!(textBoxEmail.Text.EndsWith("@yandex.ru") ||
                  textBoxEmail.Text.EndsWith("@gmail.com") ||
                  textBoxEmail.Text.EndsWith("@mail.ru") ||
                  textBoxEmail.Text.EndsWith("@outlook.com") ||
                  textBoxEmail.Text.EndsWith("@proton.me")))
            {
                MessageBox.Show("Неверный формат почты");
                return;
            }
            MailAddress from = new MailAddress("kazakovbogdan888@mail.ru", "Bogdan");
            MailAddress to = new MailAddress(textBoxEmail.Text);
            MailMessage m = new MailMessage(from, to);
            m.Subject = "Восстановление пароля";

            using (DesignerContext db = new DesignerContext())
            {
                bool flag = false;
                foreach (Designer designer in db.Designers)
                {
                    if (textBoxEmail.Text == designer.Email)
                    {
                        m.Body = "<h1>Пароль: " + designer.Password + "</h1>";
                        flag = true;
                        break;
                    }
                }
                if (!(flag))
                {
                    MessageBox.Show("Нет такого пользователя");
                    flag = false;
                    return;
                }
            }

            m.IsBodyHtml = true;
            try
            {
                SmtpClient smtp = new SmtpClient("smtp.mail.ru", 587);
                smtp.Credentials = new NetworkCredential("kazakovbogdan888@mail.ru", "SrjXNyATbKdpauW7u0ej");
                smtp.EnableSsl = true;
                smtp.Send(m);

                MessageBox.Show("Новый пароль успешно отправлен!");
                RegForm regForm = new RegForm();
                regForm.LogIn();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при отправке: " + ex.Message);
            }
        }

        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegForm regForm = new RegForm();
            regForm.LogIn();
            this.Visible = false;
        }
    }
}
