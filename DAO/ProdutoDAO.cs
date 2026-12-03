using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class ProdutoDAO
    {
        public void Inserir(Produto obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "INSERT INTO produtos (nome, preco, estoque_atual, estoque_minimo, categoria_id) VALUES (@nome, @preco, @atual, @minimo, @cat)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@preco", obj.Preco);
                cmd.Parameters.AddWithValue("@atual", obj.EstoqueAtual);
                cmd.Parameters.AddWithValue("@minimo", obj.EstoqueMinimo);
                cmd.Parameters.AddWithValue("@cat", obj.CategoriaId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Alterar(Produto obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "UPDATE produtos SET nome = @nome, preco = @preco, estoque_atual = @atual, estoque_minimo = @minimo, categoria_id = @cat WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@preco", obj.Preco);
                cmd.Parameters.AddWithValue("@atual", obj.EstoqueAtual);
                cmd.Parameters.AddWithValue("@minimo", obj.EstoqueMinimo);
                cmd.Parameters.AddWithValue("@cat", obj.CategoriaId);
                cmd.Parameters.AddWithValue("@id", obj.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM produtos WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Produto> Listar(string filtro = "", int categoriaId = 0, bool apenasEstoqueBaixo = false)
        {
            var lista = new List<Produto>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = @"SELECT p.*, c.nome AS categoria_nome 
                               FROM produtos p 
                               INNER JOIN categorias c ON p.categoria_id = c.id 
                               WHERE p.nome LIKE @filtro";

                if (categoriaId > 0)
                    sql += " AND p.categoria_id = @catId";

                if (apenasEstoqueBaixo)
                    sql += " AND p.estoque_atual <= p.estoque_minimo";

                sql += " ORDER BY p.nome";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                if (categoriaId > 0)
                    cmd.Parameters.AddWithValue("@catId", categoriaId);

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Produto
                        {
                            Id = dr.GetInt32("id"),
                            Nome = dr.GetString("nome"),
                            Preco = dr.GetDecimal("preco"),
                            EstoqueAtual = dr.GetInt32("estoque_atual"),
                            EstoqueMinimo = dr.GetInt32("estoque_minimo"),
                            CategoriaId = dr.GetInt32("categoria_id"),
                            CategoriaNome = dr.GetString("categoria_nome")
                        });
                    }
                }
            }
            return lista;
        }
    }
}