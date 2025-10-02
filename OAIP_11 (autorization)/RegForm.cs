using System;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OAIP_11__autorization_
{
    public partial class RegForm : Form
    {
        public RegForm()
        {
            InitializeComponent();
        }


        public string GetHashString(string s)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(s);
            MD5CryptoServiceProvider CSP = new MD5CryptoServiceProvider();
            byte[] byteHash = CSP.ComputeHash(bytes);
            string hash = "";
            foreach (byte b in byteHash)
            {
                hash += string.Format("{0:x2}", b);
            }
            return hash;
        }

        private void buttonReg_Click(object sender, EventArgs e)
        {

            using (DesignerContext db = new DesignerContext())
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxSurname.Text) ||
                    string.IsNullOrWhiteSpace(dateTimePickerDateOfBirth.Text) ||
                    string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
                    string.IsNullOrWhiteSpace(textBoxPhoneNumber.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDirection.Text) ||
                    string.IsNullOrWhiteSpace(dateTimePickerFirstDate.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLog.Text) ||
                    string.IsNullOrWhiteSpace(textBoxPass.Text))
                {
                    MessageBox.Show("Все поля должны быть заполнены!");
                    return;
                }
                if (!(textBoxName.Text.All(c => char.IsLetter(c))))
                {
                    MessageBox.Show("Имя должно содержать только буквы!");
                    return;
                }
                if (!(textBoxSurname.Text.All(c => char.IsLetter(c))))
                {
                    MessageBox.Show("Фамилия должна содержать только буквы!");
                    return;
                }
                if (textBoxLog.Text.Contains(" "))
                {
                    MessageBox.Show("Логин не может содержать пробелы!");
                    return;
                }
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
                if (dateTimePickerDateOfBirth.Value > DateTime.Today.AddYears(-16))
                {
                    MessageBox.Show("Для регистрации вам должно быть не менее 16 лет!");
                    return;
                }
                if (dateTimePickerDateOfBirth.Value > dateTimePickerFirstDate.Value)
                {
                    MessageBox.Show("Ваш первый заказ не может быть сделан раньше вашего рождения!");
                    return;
                }
                if (!(textBoxPhoneNumber.Text.All(c => char.IsDigit(c))))
                {
                    MessageBox.Show("Номер должен содержать только цифры!");
                    return;
                }
                
                if (textBoxPass.Text.Length < 4)
                {
                    MessageBox.Show("Пароль должен содержать не менее 4 символов");
                    return;
                }
                if (textBoxPhoneNumber.Text.Length != 11)
                {
                    MessageBox.Show("Телефон должен иметь 11 цифр!");
                    return;
                }
                

                if (db.Designers.Any(d => d.Login == textBoxLog.Text))
                {
                    MessageBox.Show("Уже есть пользователь с таким логином");
                    return;
                }
                if (db.Designers.Any(d => d.Email == textBoxEmail.Text))
                {
                    MessageBox.Show("Уже есть пользователь с такой почтой");
                    return;
                }

                Designer designer = new Designer(
                    textBoxName.Text,
                    textBoxSurname.Text,
                    dateTimePickerDateOfBirth.Value.ToShortDateString(),
                    textBoxEmail.Text,
                    textBoxPhoneNumber.Text,
                    textBoxDirection.Text,
                    dateTimePickerFirstDate.Value.ToShortDateString(),
                    textBoxLog.Text,
                    GetHashString(textBoxPass.Text)
                );
                db.Designers.Add(designer);
                db.SaveChanges();
                MessageBox.Show("Регистрация прошла успешно!");

                LogIn();
            }
        }

        private void linkLabelHaveAcc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn();
        }
        public void LogIn()
        {
            AutoForm autof = new AutoForm();
            autof.Show();
            this.Visible = false;
            return;
        }
    }
}


