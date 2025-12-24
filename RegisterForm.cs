using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace lina_ans_najiya_app
{
    public partial class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private Button btnRegister;
        private Label lblTitle;

        public RegisterForm()
        {
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Form settings
            this.Text = "Register";
            this.Size = new System.Drawing.Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label()
            {
                Text = "User Registration",
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Top = 20,
                Left = 120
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

            txtEmail = new TextBox()
            {
                PlaceholderText = "Email",
                Top = 160,
                Left = 80,
                Width = 220
            };

            btnRegister = new Button()
            {
                Text = "Register",
                Top = 210,
                Left = 140,
                Width = 100
            };

            btnRegister.Click += BtnRegister_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(txtUsername);
            this.Controls.Add(txtPassword);
            this.Controls.Add(txtEmail);
            this.Controls.Add(btnRegister);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username and password are required.");
                return;
            }

            using var con = Database.GetConnection();
            con.Open();

            try
            {
                var cmd = new SQLiteCommand(
                    "INSERT INTO Users (Username, Password, Email) VALUES (@u,@p,@e)",
                    con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@e", email);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Registration successful!");
                this.Close();
            }
            catch (SQLiteException)
            {
                MessageBox.Show("Username already exists.");
            }
        }
    }
}
