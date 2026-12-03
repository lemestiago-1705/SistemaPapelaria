using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class EstoqueDAO
    {
        public void RegistrarMovimentacao(MovimentacaoEstoque mov)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string sqlMov = "INSERT INTO movimentacoes_estoque (produto_id, tipo, quantidade) VALUES (@prodId, @tipo, @qtd)";
                    MySqlCommand cmdMov = new MySqlCommand(sqlMov, conn, trans);
                    cmdMov.Parameters.AddWithValue("@prodId", mov.ProdutoId);
                    cmdMov.Parameters.AddWithValue("@tipo", mov.Tipo);
                    cmdMov.Parameters.AddWithValue("@qtd", mov.Quantidade);
                    cmdMov.ExecuteNonQuery();

                    string sinal = mov.Tipo == "ENTRADA" ? "+" : "-";
                    string sqlProd = $"UPDATE produtos SET estoque_atual = estoque_atual {sinal} @qtd WHERE id = @prodId";
                    MySqlCommand cmdProd = new MySqlCommand(sqlProd, conn, trans);
                    cmdProd.Parameters.AddWithValue("@qtd", mov.Quantidade);
                    cmdProd.Parameters.AddWithValue("@prodId", mov.ProdutoId);
                    cmdProd.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public List<MovimentacaoEstoque> Listar()
        {
            var lista = new List<MovimentacaoEstoque>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = @"SELECT m.*, p.nome AS produto_nome 
                               FROM movimentacoes_estoque m 
                               INNER JOIN produtos p ON m.produto_id = p.id 
                               ORDER BY m.data_movimento DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new MovimentacaoEstoque
                        {
                            Id = dr.GetInt32("id"),
                            ProdutoId = dr.GetInt32("produto_id"),
                            ProdutoNome = dr.GetString("produto_nome"),
                            Tipo = dr.GetString("tipo"),
                            Quantidade = dr.GetInt32("quantidade"),
                            DataMovimento = dr.GetDateTime("data_movimento")
                        });
                    }
                }
            }
            return lista;
        }
    }
}