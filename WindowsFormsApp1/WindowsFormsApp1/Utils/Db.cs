using System;
using System.Data;
using Npgsql;

namespace WindowsFormsApp1.Utils
{
    public static class Db
    {
        // ВАЖНО: Убедись, что пароль (Password) совпадает с тем, который мы писали в DbHelper!
        private static string connectionString = "Host=localhost;Port=5432;Database=autoser;Username=postgres;Password=12345";

        // Этот метод ищут старые формы
        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        // Этот метод нужен для отчетов (если в старых формах он используется)
        public static DataTable Query(string sql)
        {
            using (var conn = GetConnection())
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var da = new NpgsqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}