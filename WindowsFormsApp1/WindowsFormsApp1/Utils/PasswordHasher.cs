using System;
using System.Security.Cryptography;
using System.Text;

namespace WindowsFormsApp1.Utils
{
    public static class PasswordHasher
    {
        // Проверка пароля (пароль от юзера, хеш из БД, соль из БД)
        public static bool Verify(string password, byte[] storedHash, byte[] storedSalt)
        {
            // В твоем SQL скрипте не указаны итерации, стандарт обычно 10000 или 1000. 
            // Если пароль не подойдет, попробуем изменить это число.
            // Для совместимости с Python/Generic генераторами часто используется HMACSHA256

            using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, storedSalt, 100000, HashAlgorithmName.SHA256))
            {
                // Генерируем хеш на основе введенного пароля и соли из БД
                var computedHash = rfc2898DeriveBytes.GetBytes(32); // 32 байта = 256 бит

                // Сравниваем полученный хеш с тем, что в БД
                return SlowEquals(storedHash, computedHash);
            }
        }

        // Безопасное сравнение массивов байтов (защита от тайминг-атак)
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }
    }
}