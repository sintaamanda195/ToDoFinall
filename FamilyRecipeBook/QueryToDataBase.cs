using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace FamilyRecipeBook
{
    internal class QueryToDataBase
    {
        private readonly DataBase _db = new DataBase();

        public DataTable GetTable(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlCommand cmd = new SqlCommand(sql, _db.GetConnection()))
            {
                if (parameters != null)
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public int ExecuteNonQuery(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlCommand cmd = new SqlCommand(sql, _db.GetConnection()))
            {
                if (parameters != null)
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                }

                _db.OpenConnection();
                try
                {
                    return cmd.ExecuteNonQuery();
                }
                finally
                {
                    _db.CloseConnection();
                }
            }
        }

        public object ExecuteScalar(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlCommand cmd = new SqlCommand(sql, _db.GetConnection()))
            {
                if (parameters != null)
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                }

                _db.OpenConnection();
                try
                {
                    return cmd.ExecuteScalar();
                }
                finally
                {
                    _db.CloseConnection();
                }
            }
        }

        // Legacy method names for compatibility
        public DataTable getTable(string sql, Dictionary<string, object> parameters = null)
        {
            return GetTable(sql, parameters);
        }

        public int giveQuery(string sql, Dictionary<string, object> parameters = null)
        {
            return ExecuteNonQuery(sql, parameters);
        }
    }
}