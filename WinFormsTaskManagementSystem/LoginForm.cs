using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsTaskManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;


            bool valid = true;
            if (username == "")
            {
                errorProvider.SetError(txtUsername, "Username is required.");
                valid = false;
            }
            if (password == "")
            {
                errorProvider.SetError(txtPassword, "Password is required.");
                valid = false;
            }
            if (!valid) return;


            try
            {
                if (UserStore.Login(username, password))
                {
                    DialogResult = DialogResult.OK;
                }
                else
                {

                    MessageBox.Show("Incorrect username or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read the user file.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void chkShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkSignUp_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SignUpForm form = new SignUpForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {

                    txtUsername.Text = form.NewUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;   
            Close();
        }
    }

}