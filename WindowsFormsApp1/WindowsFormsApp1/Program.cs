using System;
using System.Data;
using System.Security.Cryptography; // Нужно для генерации соли
using System.Windows.Forms;
using Npgsql; // Нужно для параметров
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // =============================================================
            // БЛОК СБРОСА ПАРОЛЕЙ (Запусти один раз, потом можно удалить/закомментировать)
            // =============================================================
            try
            {
                // Устанавливаем пароль "admin" для пользователя "admin"
                ResetPassword("admin", "admin");

                // Устанавливаем пароль "user" для пользователя "user"
                ResetPassword("user", "user");

                // Если ошибок не было, значит подключение к БД работает!
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД (проверьте App.config): \n" + ex.Message);
                return; // Не запускаем приложение, пока не починим конфиг
            }
            // =============================================================

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Если вход успешен — открываем главное окно
                    Application.Run(new MainForm());
                }
            }
        }

        // Метод для принудительной смены пароля в БД
        private static void ResetPassword(string username, string newPassword)
        {
            // 1. Генерируем новую соль
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            // 2. Генерируем хеш пароля с этой солью (100000 итераций, как в PasswordHasher)
            // Важно использовать те же параметры, что и в PasswordHasher.Verify!
            byte[] hash;
            using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(newPassword, salt, 100000, HashAlgorithmName.SHA256))
            {
                hash = rfc2898DeriveBytes.GetBytes(32);
            }

            // 3. Обновляем запись в БД
            string sql = "UPDATE users SET password_hash = @h, password_salt = @s WHERE username = @u";

            NpgsqlParameter[] p = {
                new NpgsqlParameter("@h", hash),
                new NpgsqlParameter("@s", salt),
                new NpgsqlParameter("@u", username)
            };

            DbHelper.Execute(sql, p);
        }
    }
}