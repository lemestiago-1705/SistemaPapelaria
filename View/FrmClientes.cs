using System;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmClientes : Form
    {
        ClienteDAO dao = new ClienteDAO();

        public FrmClientes()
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
            txtCpf.Clear();
            txtTelefone.Clear();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Nome e CPF são obrigatórios.");
                return;
            }
            try
            {
                dao.Inserir(new Cliente { Nome = txtNome.Text, Cpf = txtCpf.Text, Telefone = txtTelefone.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Cliente salvo!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return;
            try
            {
                dao.Alterar(new Cliente { Id = int.Parse(txtId.Text), Nome = txtNome.Text, Cpf = txtCpf.Text, Telefone = txtTelefone.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Cliente atualizado!");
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
                MessageBox.Show("Cliente excluído!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void dgvDados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvDados.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNome.Text = dgvDados.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
                txtCpf.Text = dgvDados.Rows[e.RowIndex].Cells["Cpf"].Value.ToString();
                txtTelefone.Text = dgvDados.Rows[e.RowIndex].Cells["Telefone"].Value.ToString();
            }
        }
    }
}