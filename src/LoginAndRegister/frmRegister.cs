using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Login_and_Register
{
    public partial class frmRegister : Form
    {
        private bool returningToLogin;

        public frmRegister()
        {
            InitializeComponent();
            // frmLogin (the main form) is hidden while this form is open; closing this window ends the app.
            this.FormClosed += (s, e) => { if (!returningToLogin) Application.Exit(); };
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            if (username.Length == 0 || txtPassword.Text.Length == 0 || txtConPassword.Text.Length == 0)
            {
                MessageBox.Show("Username and Password fields are required", "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (username.Length > 50)
            {
                MessageBox.Show("Username must be 50 characters or fewer", "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtPassword.Text == txtConPassword.Text)
            {
                try
                {
                    if (UserAccount.Exists(username))
                    {
                        MessageBox.Show("That username is already taken, Please choose another", "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtUsername.Focus();
                        return;
                    }
                    UserAccount.Register(username, txtPassword.Text);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                txtUsername.Text = "";
                txtPassword.Text = "";
                txtConPassword.Text = "";
                txtUsername.Focus();

                MessageBox.Show("Your Account has been Successfully Created", "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Password does not match, Please Re-enter", "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Text = "";
                txtConPassword.Text = "";
                txtPassword.Focus();
            }
        }

        private void checkbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbxShowPas.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtConPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '•';
                txtConPassword.PasswordChar = '•';
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConPassword.Text = "";
            txtUsername.Focus();
        }

        private void clickLogin_Click(object sender, EventArgs e)
        {
            var login = Application.OpenForms.OfType<frmLogin>().FirstOrDefault() ?? new frmLogin();
            login.Show();
            returningToLogin = true;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Goodbye");
            Application.Exit();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }
    }
}
