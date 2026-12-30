using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace TourismManagementSystem.Database
{
    public static class Db
    {
        public const string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=TourismManagementSystemDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";

        public static SqlConnection OpenConnection()
        {
            var con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }

        public static DataTable GetTable(string sql, params (string, object)[] parameters)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddValues(cmd, parameters);
                var table = new DataTable();
                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(table);
                return table;
            }
        }

        public static int RunQuery(string sql, params (string, object)[] parameters)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddValues(cmd, parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object GetValue(string sql, params (string, object)[] parameters)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddValues(cmd, parameters);
                return cmd.ExecuteScalar();
            }
        }

        public static int GetInt(string sql, params (string, object)[] parameters)
        {
            object value = GetValue(sql, parameters);
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        public static decimal GetDecimal(string sql, params (string, object)[] parameters)
        {
            object value = GetValue(sql, parameters);
            return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }

        public static void AddValues(SqlCommand cmd, (string, object)[] parameters)
        {
            foreach (var (name, value) in parameters)
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static string FormatMoney(decimal amount)
        {
            return "৳" + amount.ToString("#,##0");
        }
    }

    public static class Session
    {
        public static int UserId;
        public static string SystemId = "";
        public static string Role = "";
        public static string FullName = "";
        public static int CustomerId;
        public static int AdminId;

        public static void Logout()
        {
            UserId = 0; SystemId = ""; Role = ""; FullName = "";
            CustomerId = 0; AdminId = 0;
        }
    }
}
