using System;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmCategorias : Form
    {
        CategoriaDAO dao = new CategoriaDAO();

        public FrmCategorias()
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
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome."); return; }
            try
            {
                dao.Inserir(new Categoria { Nome = txtNome.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Categoria salva!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNome.Text)) return;
            try
            {
                dao.Alterar(new Categoria { Id = int.Parse(txtId.Text), Nome = txtNome.Text });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Categoria atualizada!");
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
                MessageBox.Show("Categoria excluída!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void dgvDados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvDados.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNome.Text = dgvDados.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
            }
        }
    }
}