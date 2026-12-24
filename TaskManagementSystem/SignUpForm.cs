using System;
using System.Windows.Forms;

namespace TaskManagementSystem
{
    public partial class SignUpForm : Form
    {
        private readonly UserManager userManager = new UserManager();

        public SignUpForm()
        {
            InitializeComponent();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                userManager.Register(
                    txtUsername.Text,
                    txtPassword.Text,
                    txtConfirmPassword.Text);

                MessageBox.Show(
                    "Registration Successful! You can sign in now.",
                    "Sign Up",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Check your input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkSignIn_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }
    }
}
