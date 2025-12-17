using System;
using System.Data;
using Npgsql; 

namespace WindowsFormsApp1.Utils
{
    public static class DbHelper
    {
        // ВНИМАНИЕ: Здесь должно быть написано autoser, а не try_3 !
        private static readonly string ConnectionString = "Host=localhost;Port=5432;Database=autoser;Username=postgres;Password=12345";

        public static DataTable Query(string sql, params NpgsqlParameter[] parameters)
        {
            using (var con = new NpgsqlConnection(ConnectionString))
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static int Execute(string sql, params NpgsqlParameter[] parameters)
        {
            using (var con = new NpgsqlConnection(ConnectionString))
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                con.Open();
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}