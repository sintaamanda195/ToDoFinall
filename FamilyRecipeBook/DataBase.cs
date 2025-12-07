using System.Data.SqlClient;

namespace FamilyRecipeBook
{
    internal class DataBase
    {
        // TODO: Replace with your real connection string or move to config
        private readonly SqlConnection _connection = new SqlConnection(@"Data Source=DESKTOP-L7AN3QL\SQLEXPRESS;Initial Catalog=todo;Integrated Security=True");

        public void OpenConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Closed)
                _connection.Open();
        }

        public void CloseConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
                _connection.Close();
        }

        public SqlConnection GetConnection() => _connection;
    }
}