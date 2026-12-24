using System;
using System.Windows.Forms;

namespace TaskManagementSystem
{
    public partial class SignInForm : Form
    {
        private readonly UserManager userManager = new UserManager();

        public SignInForm()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            User user;

            try
            {
                user = userManager.SignIn(txtUsername.Text, txtPassword.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Check your input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show(
                    "Invalid username or password!",
                    "Sign In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Login Successful!",
                "Sign In",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            OpenMainForm(user);
        }

        private void OpenMainForm(User user)
        {
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            this.Hide();

            using (MainForm mainForm = new MainForm(user))
            {
                mainForm.ShowDialog();

                // Logout returns to this form; the X button ends the program
                if (mainForm.IsLoggedOut)
                {
                    this.Show();
                    txtPassword.Focus();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkSignUp_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SignUpForm signUpForm = new SignUpForm())
            {
                signUpForm.ShowDialog(this);
            }
        }
    }
}
