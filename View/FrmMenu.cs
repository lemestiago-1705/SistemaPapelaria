using System;
using System.Windows.Forms;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.View
{
    public partial class FrmMenu : Form
    {
        private Usuario _usuarioLogado;

        public FrmMenu(Usuario usuario)
        {
            InitializeComponent();
            _usuarioLogado = usuario;
            lblUsuario.Text = "Operador: " + _usuarioLogado.Nome;

            btnUsuarios.Click += (s, e) => new FrmUsuarios().ShowDialog();
            btnClientes.Click += (s, e) => new FrmClientes().ShowDialog();
            btnFornecedores.Click += (s, e) => new FrmFornecedores().ShowDialog();
            btnCategorias.Click += (s, e) => new FrmCategorias().ShowDialog();
            btnProdutos.Click += (s, e) => new FrmProdutos().ShowDialog();
            btnEstoque.Click += (s, e) => new FrmEstoque().ShowDialog();
            btnVendas.Click += (s, e) => new FrmVendas(_usuarioLogado).ShowDialog();
            btnRelatorio.Click += (s, e) => new FrmHistoricoVendas().ShowDialog();
        }
    }
}