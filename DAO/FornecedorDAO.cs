using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class FornecedorDAO
    {
        public void Inserir(Fornecedor obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "INSERT INTO fornecedores (razao_social, cnpj, telefone) VALUES (@razao, @cnpj, @telefone)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@razao", obj.RazaoSocial);
                cmd.Parameters.AddWithValue("@cnpj", obj.Cnpj);
                cmd.Parameters.AddWithValue("@telefone", obj.Telefone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Alterar(Fornecedor obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "UPDATE fornecedores SET razao_social = @razao, cnpj = @cnpj, telefone = @telefone WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@razao", obj.RazaoSocial);
                cmd.Parameters.AddWithValue("@cnpj", obj.Cnpj);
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
                string sql = "DELETE FROM fornecedores WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Fornecedor> Listar(string filtro = "")
        {
            var lista = new List<Fornecedor>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM fornecedores WHERE razao_social LIKE @filtro OR cnpj LIKE @filtro ORDER BY razao_social";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Fornecedor
                        {
                            Id = dr.GetInt32("id"),
                            RazaoSocial = dr.GetString("razao_social"),
                            Cnpj = dr.GetString("cnpj"),
                            Telefone = dr.IsDBNull(dr.GetOrdinal("telefone")) ? "" : dr.GetString("telefone")
                        });
                    }
                }
            }
            return lista;
        }
    }
}