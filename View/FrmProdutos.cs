using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmProdutos : Form
    {
        ProdutoDAO dao = new ProdutoDAO();
        CategoriaDAO catDao = new CategoriaDAO();

        public FrmProdutos()
        {
            InitializeComponent();
            btnSalvar.Click += btnSalvar_Click;
            btnEditar.Click += btnEditar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += (s, e) => Limpar();
            txtPesquisa.TextChanged += (s, e) => AtualizarGrid();
            cmbFiltroCategoria.SelectedIndexChanged += (s, e) => AtualizarGrid();
            chkEstoqueBaixo.CheckedChanged += (s, e) => AtualizarGrid();
            dgvDados.CellClick += dgvDados_CellClick;

            CarregarCategorias();
            AtualizarGrid();
        }

        private void CarregarCategorias()
        {
            var cats = catDao.Listar();
            cmbCategoria.DataSource = new List<Categoria>(cats);
            cmbCategoria.DisplayMember = "Nome";
            cmbCategoria.ValueMember = "Id";

            var filtroCats = new List<Categoria> { new Categoria { Id = 0, Nome = "Todas" } };
            filtroCats.AddRange(cats);
            cmbFiltroCategoria.DataSource = filtroCats;
            cmbFiltroCategoria.DisplayMember = "Nome";
            cmbFiltroCategoria.ValueMember = "Id";
        }

        private void AtualizarGrid()
        {
            int catId = cmbFiltroCategoria.SelectedValue is int id ? id : 0;
            dgvDados.DataSource = dao.Listar(txtPesquisa.Text, catId, chkEstoqueBaixo.Checked);
        }

        private void Limpar()
        {
            txtId.Clear();
            txtNome.Clear();
            txtPreco.Clear();
            txtEstoqueAtual.Clear();
            txtEstoqueMinimo.Clear();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                MessageBox.Show("Preencha nome e preço.");
                return;
            }
            try
            {
                dao.Inserir(new Produto
                {
                    Nome = txtNome.Text,
                    Preco = decimal.Parse(txtPreco.Text),
                    EstoqueAtual = int.Parse(txtEstoqueAtual.Text),
                    EstoqueMinimo = int.Parse(txtEstoqueMinimo.Text),
                    CategoriaId = (int)cmbCategoria.SelectedValue
                });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Produto salvo!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return;
            try
            {
                dao.Alterar(new Produto
                {
                    Id = int.Parse(txtId.Text),
                    Nome = txtNome.Text,
                    Preco = decimal.Parse(txtPreco.Text),
                    EstoqueAtual = int.Parse(txtEstoqueAtual.Text),
                    EstoqueMinimo = int.Parse(txtEstoqueMinimo.Text),
                    CategoriaId = (int)cmbCategoria.SelectedValue
                });
                Limpar();
                AtualizarGrid();
                MessageBox.Show("Produto atualizado!");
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
                MessageBox.Show("Produto excluído!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void dgvDados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvDados.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNome.Text = dgvDados.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
                txtPreco.Text = dgvDados.Rows[e.RowIndex].Cells["Preco"].Value.ToString();
                txtEstoqueAtual.Text = dgvDados.Rows[e.RowIndex].Cells["EstoqueAtual"].Value.ToString();
                txtEstoqueMinimo.Text = dgvDados.Rows[e.RowIndex].Cells["EstoqueMinimo"].Value.ToString();
                cmbCategoria.SelectedValue = dgvDados.Rows[e.RowIndex].Cells["CategoriaId"].Value;
            }
        }
    }
}