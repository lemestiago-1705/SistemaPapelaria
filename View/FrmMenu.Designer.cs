using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmMenu
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblUsuario;
        private Button btnUsuarios;
        private Button btnClientes;
        private Button btnFornecedores;
        private Button btnCategorias;
        private Button btnProdutos;
        private Button btnEstoque;
        private Button btnVendas;
        private Button btnRelatorio;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label { Text = "Sistema Gerenciador de Papelaria", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            lblUsuario = new Label { Name = "lblUsuario", Text = "Operador:", Font = new Font("Segoe UI", 10), Location = new Point(32, 55), AutoSize = true };

            btnVendas = new Button { Name = "btnVendas", Text = "Nova Venda (PDV)", Location = new Point(30, 95), Size = new Size(200, 45), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnProdutos = new Button { Name = "btnProdutos", Text = "Produtos", Location = new Point(250, 95), Size = new Size(200, 45) };
            btnEstoque = new Button { Name = "btnEstoque", Text = "Controle de Estoque", Location = new Point(30, 155), Size = new Size(200, 45) };
            btnRelatorio = new Button { Name = "btnRelatorio", Text = "Histórico e Relatórios", Location = new Point(250, 155), Size = new Size(200, 45) };
            btnClientes = new Button { Name = "btnClientes", Text = "Clientes", Location = new Point(30, 215), Size = new Size(200, 45) };
            btnFornecedores = new Button { Name = "btnFornecedores", Text = "Fornecedores", Location = new Point(250, 215), Size = new Size(200, 45) };
            btnCategorias = new Button { Name = "btnCategorias", Text = "Categorias", Location = new Point(30, 275), Size = new Size(200, 45) };
            btnUsuarios = new Button { Name = "btnUsuarios", Text = "Usuários", Location = new Point(250, 275), Size = new Size(200, 45) };

            ClientSize = new Size(480, 355);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Menu Principal - Papelaria";
            Controls.AddRange(new Control[] { lblTitulo, lblUsuario, btnVendas, btnProdutos, btnEstoque, btnRelatorio, btnClientes, btnFornecedores, btnCategorias, btnUsuarios });
        }
    }
}