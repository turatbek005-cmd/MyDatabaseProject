using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class LoginForm : Form
    {
        // WinAPI для подсказок в полях (placeholder)
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            InitializeComponent();
            SetPlaceholder(txtUsername, "Логин");
            SetPlaceholder(txtPassword, "Пароль");

            // Центрируем форму при запуске
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
        }

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(50, 30);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(200, 20);
            this.txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(50, 70);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 20);
            this.txtPassword.TabIndex = 1;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(100, 110);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 30);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // LoginForm
            // 
            this.ClientSize = new System.Drawing.Size(300, 180);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            try
            {
                // Запрос к БД для поиска пользователя
                string sql = "SELECT role, password_hash, password_salt FROM users WHERE username = @u";
                NpgsqlParameter[] outputParams = { new NpgsqlParameter("@u", username) };

                DataTable dt = DbHelper.Query(sql, outputParams);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    byte[] storedHash = (byte[])row["password_hash"];
                    byte[] storedSalt = (byte[])row["password_salt"];
                    string role = row["role"].ToString();

                    // ВНИМАНИЕ: Если пароли из твоего SQL скрипта не подходят, 
                    // возможно количество итераций хеширования отличается.
                    // Но мы пробуем стандарт.

                    // Для теста: можно временно отключить проверку хеша и пускать всех, 
                    // если раскомментировать строку ниже:
                    // bool isValid = true; 

                    bool isValid = PasswordHasher.Verify(password, storedHash, storedSalt);

                    if (isValid)
                    {
                        // Сохраняем сессию
                        UserSession.Username = username;
                        UserSession.Role = role;

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль!");
                    }
                }
                else
                {
                    MessageBox.Show("Пользователь не найден!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
            }
        }
    }
}