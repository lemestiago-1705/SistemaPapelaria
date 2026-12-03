using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class VendaDAO
    {
        public void RegistrarVenda(Venda venda)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string sqlVenda = "INSERT INTO vendas (valor_total, cliente_id, usuario_id) VALUES (@total, @clienteId, @usuarioId); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmdVenda = new MySqlCommand(sqlVenda, conn, trans);
                    cmdVenda.Parameters.AddWithValue("@total", venda.ValorTotal);
                    cmdVenda.Parameters.AddWithValue("@clienteId", venda.ClienteId);
                    cmdVenda.Parameters.AddWithValue("@usuarioId", venda.UsuarioId);

                    int vendaId = Convert.ToInt32(cmdVenda.ExecuteScalar());

                    foreach (var item in venda.Itens)
                    {
                        string sqlItem = "INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario) VALUES (@vendaId, @prodId, @qtd, @preco)";
                        MySqlCommand cmdItem = new MySqlCommand(sqlItem, conn, trans);
                        cmdItem.Parameters.AddWithValue("@vendaId", vendaId);
                        cmdItem.Parameters.AddWithValue("@prodId", item.ProdutoId);
                        cmdItem.Parameters.AddWithValue("@qtd", item.Quantidade);
                        cmdItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                        cmdItem.ExecuteNonQuery();

                        string sqlBaixa = "UPDATE produtos SET estoque_atual = estoque_atual - @qtd WHERE id = @prodId";
                        MySqlCommand cmdBaixa = new MySqlCommand(sqlBaixa, conn, trans);
                        cmdBaixa.Parameters.AddWithValue("@qtd", item.Quantidade);
                        cmdBaixa.Parameters.AddWithValue("@prodId", item.ProdutoId);
                        cmdBaixa.ExecuteNonQuery();

                        string sqlMov = "INSERT INTO movimentacoes_estoque (produto_id, tipo, quantidade) VALUES (@prodId, 'SAIDA', @qtd)";
                        MySqlCommand cmdMov = new MySqlCommand(sqlMov, conn, trans);
                        cmdMov.Parameters.AddWithValue("@prodId", item.ProdutoId);
                        cmdMov.Parameters.AddWithValue("@qtd", item.Quantidade);
                        cmdMov.ExecuteNonQuery();
                    }

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public List<Venda> ListarPorPeriodo(DateTime inicio, DateTime fim)
        {
            var lista = new List<Venda>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = @"SELECT v.*, c.nome AS cliente_nome, u.nome AS usuario_nome 
                               FROM vendas v
                               INNER JOIN clientes c ON v.cliente_id = c.id
                               INNER JOIN usuarios u ON v.usuario_id = u.id
                               WHERE DATE(v.data_venda) BETWEEN @inicio AND @fim
                               ORDER BY v.data_venda DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@inicio", inicio.Date);
                cmd.Parameters.AddWithValue("@fim", fim.Date);
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Venda
                        {
                            Id = dr.GetInt32("id"),
                            DataVenda = dr.GetDateTime("data_venda"),
                            ValorTotal = dr.GetDecimal("valor_total"),
                            ClienteId = dr.GetInt32("cliente_id"),
                            ClienteNome = dr.GetString("cliente_nome"),
                            UsuarioId = dr.GetInt32("usuario_id"),
                            UsuarioNome = dr.GetString("usuario_nome")
                        });
                    }
                }
            }
            return lista;
        }
    }
}