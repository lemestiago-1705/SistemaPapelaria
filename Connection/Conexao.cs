using MySql.Data.MySqlClient;

namespace SistemaPapelaria.Connection
{
    public class Conexao
    {
        private static string connString = "Server=localhost;Database=papelaria_db;Uid=root;Pwd=Tiago1705;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }
    }
}