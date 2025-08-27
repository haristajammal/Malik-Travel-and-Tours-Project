using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Data;
namespace Malik_Travel_and_Tours
{
        public static class DatabaseHelper
        {
            private static string connectionString = "server=sql12.freesqldatabase.com;user=sql12795944;password=Yt7lWinGyB;database=sql12795944;";
            public static void AddExpense(string expense, int amount, DateTime date)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO expenses (expense, amount, date) VALUES (@expense, @amount, @date)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@expense", expense);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.ExecuteNonQuery();
                }
            }
        public static DataTable ExecuteSelectQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public static DataTable ExecuteSelectQuery(string query)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return dt;
        }
        public static void UpdateExpense(int id, string expense, int? amount, DateTime? date)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Build query dynamically based on which parameters are provided (not null or empty)
                List<string> setClauses = new List<string>();
                if (!string.IsNullOrEmpty(expense))
                    setClauses.Add("expense = @expense");
                if (amount.HasValue)
                    setClauses.Add("amount = @amount");
                if (date.HasValue)
                    setClauses.Add("date = @date");

                if (setClauses.Count == 0)
                    throw new ArgumentException("No fields to update.");

                string setClause = string.Join(", ", setClauses);
                string query = $"UPDATE expenses SET {setClause} WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    if (!string.IsNullOrEmpty(expense))
                        cmd.Parameters.AddWithValue("@expense", expense);
                    if (amount.HasValue)
                        cmd.Parameters.AddWithValue("@amount", amount.Value);
                    if (date.HasValue)
                        cmd.Parameters.AddWithValue("@date", date.Value);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        throw new Exception("No expense found with given ID.");
                }
            }
        }
        public static void AddIncome(string destination, int amount, DateTime date)
{
    using (MySqlConnection conn = new MySqlConnection(connectionString))
    {
        conn.Open();
        string query = "INSERT INTO income (destination, amount, date) VALUES (@destination, @amount, @date)";
        using (MySqlCommand cmd = new MySqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@destination", destination);
            cmd.Parameters.AddWithValue("@amount", amount);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
        }
    }
}

        public static void UpdateIncome(int id, string destination, int? amount, DateTime? date)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var updates = new List<string>();
                var cmd = new MySqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrEmpty(destination))
                {
                    updates.Add("destination = @destination");
                    cmd.Parameters.AddWithValue("@destination", destination);
                }

                if (amount.HasValue)
                {
                    updates.Add("amount = @amount");
                    cmd.Parameters.AddWithValue("@amount", amount.Value);
                }

                if (date.HasValue)
                {
                    updates.Add("date = @date");
                    cmd.Parameters.AddWithValue("@date", date.Value);
                }

                if (updates.Count == 0)
                    throw new Exception("No fields to update.");

                string query = $"UPDATE income SET {string.Join(", ", updates)} WHERE id = @id";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteIncome(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM income WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    throw new Exception("No record found with that ID.");
                }
            }
        }
        public static void DeleteExpense(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM expenses WHERE id = @id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                        throw new Exception("No expense found with the given ID.");
                }
            }
        }

        // You can add similar methods here for UpdateExpense, DeleteExpense, etc.
    }

}
