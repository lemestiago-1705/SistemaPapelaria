using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class ClienteDAO
    {
        public void Inserir(Cliente obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "INSERT INTO clientes (nome, cpf, telefone) VALUES (@nome, @cpf, @telefone)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@cpf", obj.Cpf);
                cmd.Parameters.AddWithValue("@telefone", obj.Telefone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Alterar(Cliente obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "UPDATE clientes SET nome = @nome, cpf = @cpf, telefone = @telefone WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@cpf", obj.Cpf);
                cmd.Parameters.AddWithValue("@telefone", obj.Telefone);
                cmd.Parameters.AddWithValue("@id", obj.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM clientes WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Cliente> Listar(string filtro = "")
        {
            var lista = new List<Cliente>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM clientes WHERE nome LIKE @filtro OR cpf LIKE @filtro ORDER BY nome";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Cliente
                        {
                            Id = dr.GetInt32("id"),
                            Nome = dr.GetString("nome"),
                            Cpf = dr.GetString("cpf"),
                            Telefone = dr.IsDBNull(dr.GetOrdinal("telefone")) ? "" : dr.GetString("telefone")
                        });
                    }
                }
            }
            return lista;
        }
    }
}