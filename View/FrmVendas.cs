using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmVendas : Form
    {
        private Usuario _usuario;
        private List<ItemVenda> _carrinho = new List<ItemVenda>();
        private ClienteDAO cliDao = new ClienteDAO();
        private ProdutoDAO prodDao = new ProdutoDAO();
        private VendaDAO vendaDao = new VendaDAO();

        public FrmVendas(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;

            btnAdicionarItem.Click += btnAdicionarItem_Click;
            btnRemoverItem.Click += btnRemoverItem_Click;
            btnFinalizarVenda.Click += btnFinalizarVenda_Click;

            CarregarCombos();
        }

        private void CarregarCombos()
        {
            cmbCliente.DataSource = cliDao.Listar();
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "Id";

            cmbProduto.DataSource = prodDao.Listar();
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "Id";
        }

        private void AtualizarCarrinho()
        {
            dgvItens.DataSource = null;
            dgvItens.DataSource = _carrinho;
            decimal total = _carrinho.Sum(i => i.Subtotal);
            lblTotal.Text = total.ToString("C2");
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (!(cmbProduto.SelectedItem is Produto prod)) return;
            if (!int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
            {
                MessageBox.Show("Quantidade inválida.");
                return;
            }
            if (qtd > prod.EstoqueAtual)
            {
                MessageBox.Show($"Estoque insuficiente. Disponível: {prod.EstoqueAtual}");
                return;
            }

            _carrinho.Add(new ItemVenda
            {
                ProdutoId = prod.Id,
                ProdutoNome = prod.Nome,
                Quantidade = qtd,
                PrecoUnitario = prod.Preco
            });

            txtQuantidade.Clear();
            AtualizarCarrinho();
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.CurrentRow != null)
            {
                _carrinho.RemoveAt(dgvItens.CurrentRow.Index);
                AtualizarCarrinho();
            }
        }

        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            if (_carrinho.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto à venda.");
                return;
            }

            try
            {
                Venda venda = new Venda
                {
                    ClienteId = (int)cmbCliente.SelectedValue,
                    UsuarioId = _usuario.Id,
                    ValorTotal = _carrinho.Sum(i => i.Subtotal),
                    Itens = _carrinho
                };

                vendaDao.RegistrarVenda(venda);
                _carrinho.Clear();
                AtualizarCarrinho();
                CarregarCombos();
                MessageBox.Show("Venda finalizada e estoque atualizado!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao finalizar venda: " + ex.Message);
            }
        }
    }
}