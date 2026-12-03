using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class CategoriaDAO
    {
        public void Inserir(Categoria obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "INSERT INTO categorias (nome) VALUES (@nome)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Alterar(Categoria obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "UPDATE categorias SET nome = @nome WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@id", obj.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM categorias WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Categoria> Listar(string filtro = "")
        {
            var lista = new List<Categoria>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM categorias WHERE nome LIKE @filtro ORDER BY nome";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria
                        {
                            Id = dr.GetInt32("id"),
                            Nome = dr.GetString("nome")
                        });
                    }
                }
            }
            return lista;
        }
    }
}