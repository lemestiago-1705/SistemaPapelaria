using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class UsuarioDAO
    {
        public Usuario Login(string login, string senha)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM usuarios WHERE login = @login AND senha = @senha";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@senha", senha);
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Usuario
                        {
                            Id = dr.GetInt32("id"),
                            Nome = dr.GetString("nome"),
                            Login = dr.GetString("login"),
                            Senha = dr.GetString("senha")
                        };
                    }
                }
            }
            return null;
        }

        public void Inserir(Usuario obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "INSERT INTO usuarios (nome, login, senha) VALUES (@nome, @login, @senha)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@login", obj.Login);
                cmd.Parameters.AddWithValue("@senha", obj.Senha);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Alterar(Usuario obj)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "UPDATE usuarios SET nome = @nome, login = @login, senha = @senha WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", obj.Nome);
                cmd.Parameters.AddWithValue("@login", obj.Login);
                cmd.Parameters.AddWithValue("@senha", obj.Senha);
                cmd.Parameters.AddWithValue("@id", obj.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM usuarios WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> Listar(string filtro = "")
        {
            var lista = new List<Usuario>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM usuarios WHERE nome LIKE @filtro ORDER BY nome";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Id = dr.GetInt32("id"),
                            Nome = dr.GetString("nome"),
                            Login = dr.GetString("login"),
                            Senha = dr.GetString("senha")
                        });
                    }
                }
            }
            return lista;
        }
    }
}