using System;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmEstoque : Form
    {
        EstoqueDAO estoqueDao = new EstoqueDAO();
        ProdutoDAO prodDao = new ProdutoDAO();

        public FrmEstoque()
        {
            InitializeComponent();
            btnRegistrar.Click += btnRegistrar_Click;

            cmbProduto.DataSource = prodDao.Listar();
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "Id";
            cmbTipo.SelectedIndex = 0;
            AtualizarGrid();
        }

        private void AtualizarGrid() => dgvMovimentacoes.DataSource = estoqueDao.Listar();

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }
            try
            {
                estoqueDao.RegistrarMovimentacao(new MovimentacaoEstoque
                {
                    ProdutoId = (int)cmbProduto.SelectedValue,
                    Tipo = cmbTipo.Text,
                    Quantidade = qtd
                });
                txtQuantidade.Clear();
                AtualizarGrid();
                MessageBox.Show("Movimentação registrada e estoque atualizado!");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }
    }
}