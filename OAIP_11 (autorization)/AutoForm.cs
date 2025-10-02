using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OAIP_11__autorization_
{
    public partial class AutoForm : Form
    {
        public AutoForm()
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

        private void buttonLogIn_Click(object sender, EventArgs e)
        {
            using (DesignerContext db = new DesignerContext())
            {
                foreach (Designer designer in db.Designers)
                {
                    if (textBoxLog.Text == designer.Login && this.GetHashString(textBoxPass.Text) == designer.Password)
                    {
                        MessageBox.Show("Вход успешен!");
                        DesignerForm designerForm = new DesignerForm();
                        designerForm.setDesignerData(designer);
                        designerForm.Show();
                        this.Visible = false;
                        return;
                    }
                }
                MessageBox.Show("Логин или пароль указан неверно!");
            }

        }

        private void linkLabelFogotPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RecoveryPassForm recoveryPassf = new RecoveryPassForm();
            recoveryPassf.Show();
            this.Visible = false;
            return;
        }

        private void linkLabelCreateAkk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegForm regf = new RegForm();
            regf.Show();
            this.Visible = false;
            return;
        }
    }
}
