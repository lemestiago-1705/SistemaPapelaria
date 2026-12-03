using System;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmUsuarios : Form
    {
        UsuarioDAO dao = new UsuarioDAO();

        public FrmUsuarios()
        {
            InitializeComponent();
            btnSalvar.Click += btnSalvar_Click;
            btnEditar.Click += btnEditar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += (s, e) => Limpar();
            txtPesquisa.TextChanged += (s, e) => AtualizarGrid();
            dgvDados.CellClick += dgvDados_CellClick;
            AtualizarGrid();
        }

        private void AtualizarGrid() => dgvDados.DataSource = dao.Listar(txtPesquisa.Text);

        private void Limpar()
        {
            txtId.Clear();
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.");
                return;
            }
            try
            {
                dao.Inserir(new Usuario { Nome = txtNome.Text, Login = txtLogin.Text, Senha = txtSenha.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Usuário salvo!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return;
            try
            {
                dao.Alterar(new Usuario { Id = int.Parse(txtId.Text), Nome = txtNome.Text, Login = txtLogin.Text, Senha = txtSenha.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Usuário atualizado!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return;
            try
            {
                dao.Excluir(int.Parse(txtId.Text));
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Usuário excluído!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void dgvDados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvDados.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNome.Text = dgvDados.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
                txtLogin.Text = dgvDados.Rows[e.RowIndex].Cells["Login"].Value.ToString();
                txtSenha.Text = dgvDados.Rows[e.RowIndex].Cells["Senha"].Value.ToString();
            }
        }
    }
}