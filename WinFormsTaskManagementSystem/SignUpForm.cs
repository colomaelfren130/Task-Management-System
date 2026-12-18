using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsTaskManagementSystem
{
    public partial class SignUpForm : Form
    {

        public string NewUsername { get; private set; } = "";

        public SignUpForm()
        {
            InitializeComponent();
        }





        private bool ValidateInput()
        {
            errorProvider1.Clear();
            bool valid = true;

            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (fullName == "")
            {
                errorProvider1.SetError(txtFullName, "Full name is required.");
                valid = false;
            }

            if (username == "")
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                valid = false;
            }
            else if (!Regex.IsMatch(username, "^[A-Za-z0-9_]{4,20}$"))
            {
                errorProvider1.SetError(txtUsername, "Use 4 to 20 letters, numbers, or underscores.");
                valid = false;
            }

            if (password.Length < 6)
            {
                errorProvider1.SetError(txtPassword, "Password must be at least 6 characters.");
                valid = false;
            }

            if (confirm != password)
            {
                errorProvider1.SetError(txtConfirmPassword, "Passwords do not match.");
                valid = false;
            }

            return valid;
        }


        private void btnSignUp_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string username = txtUsername.Text.Trim();

            try
            {
                if (UserStore.UsernameExists(username))
                {
                    errorProvider1.SetError(txtUsername, "That username is already taken.");
                    return;
                }

                UserStore.Register(txtFullName.Text.Trim(), username, txtPassword.Text);

                NewUsername = username;
                MessageBox.Show("Account created. You can now log in.", "Sign Up",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create the account.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
          
        }

        private void chkShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            bool hide = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = hide;
            txtConfirmPassword.UseSystemPasswordChar = hide;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }
    }
}

