using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OAIP_11__autorization_
{
    public partial class DesignerForm : Form
    {
        public DesignerForm()
        {
            InitializeComponent();
        }
        public void setDesignerData(Designer designer)
        {
            this.labelName.Text += $" {designer.Name}";
            this.labelSurname.Text += $" {designer.Surname}";
            this.labelDateOfBirth.Text += $" {designer.DateOfBirth}";
            this.labelEmail.Text += $" {designer.Email}";
            this.labelPhoneNumber.Text += $" {designer.PhoneNumber}";
            this.labelDirection.Text += $" {designer.Direction}";
            this.labelFirstDate.Text += $" {designer.FirstDate}";
            this.labelLog.Text += $" {designer.Login}";
        }

        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegForm regForm = new RegForm();
            regForm.LogIn();
            this.Visible = false;
            return;
        }
    }
}
