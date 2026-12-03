using System;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmFornecedores : Form
    {
        FornecedorDAO dao = new FornecedorDAO();

        public FrmFornecedores()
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
            txtRazaoSocial.Clear();
            txtCnpj.Clear();
            txtTelefone.Clear();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text) || string.IsNullOrWhiteSpace(txtCnpj.Text))
            {
                MessageBox.Show("Razão Social e CNPJ são obrigatórios.");
                return;
            }
            try
            {
                dao.Inserir(new Fornecedor { RazaoSocial = txtRazaoSocial.Text, Cnpj = txtCnpj.Text, Telefone = txtTelefone.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Fornecedor salvo!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return;
            try
            {
                dao.Alterar(new Fornecedor { Id = int.Parse(txtId.Text), RazaoSocial = txtRazaoSocial.Text, Cnpj = txtCnpj.Text, Telefone = txtTelefone.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Fornecedor atualizado!");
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
                MessageBox.Show("Fornecedor excluído!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void dgvDados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvDados.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtRazaoSocial.Text = dgvDados.Rows[e.RowIndex].Cells["RazaoSocial"].Value.ToString();
                txtCnpj.Text = dgvDados.Rows[e.RowIndex].Cells["Cnpj"].Value.ToString();
                txtTelefone.Text = dgvDados.Rows[e.RowIndex].Cells["Telefone"].Value.ToString();
            }
        }
    }
}