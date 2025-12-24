using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace lina_ans_najiya_app
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblTitle;

        public LoginForm()
        {
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Form settings
            this.Text = "Login";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label()
            {
                Text = "User Login",
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Top = 20,
                Left = 140
            };

            txtUsername = new TextBox()
            {
                PlaceholderText = "Username",
                Top = 80,
                Left = 80,
                Width = 220
            };

            txtPassword = new TextBox()
            {
                PlaceholderText = "Password",
                UseSystemPasswordChar = true,
                Top = 120,
                Left = 80,
                Width = 220
            };

            btnLogin = new Button()
            {
                Text = "Login",
                Top = 170,
                Left = 80,
                Width = 100
            };

            btnRegister = new Button()
            {
                Text = "Register",
                Top = 170,
                Left = 200,
                Width = 100
            };

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(txtUsername);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            using var con = Database.GetConnection();
            con.Open();

            var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p",
                con);

            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count == 1)
            {
                MessageBox.Show("Login successful!");

                this.Hide();
                new Form1().Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            new RegisterForm().ShowDialog();
        }
    }
}
