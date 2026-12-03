using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmVendas
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblCliente, lblProduto, lblQtd, lblItens, lblTextoTotal, lblTotal;
        private ComboBox cmbCliente, cmbProduto;
        private TextBox txtQuantidade;
        private Button btnAdicionarItem, btnRemoverItem, btnFinalizarVenda;
        private DataGridView dgvItens;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCliente = new Label { Text = "Cliente:", Location = new Point(20, 20), AutoSize = true };
            cmbCliente = new ComboBox { Name = "cmbCliente", Location = new Point(20, 40), Width = 540, DropDownStyle = ComboBoxStyle.DropDownList };

            lblProduto = new Label { Text = "Produto:", Location = new Point(20, 75), AutoSize = true };
            cmbProduto = new ComboBox { Name = "cmbProduto", Location = new Point(20, 95), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList };

            lblQtd = new Label { Text = "Qtd:", Location = new Point(345, 75), AutoSize = true };
            txtQuantidade = new TextBox { Name = "txtQuantidade", Location = new Point(345, 95), Width = 80 };

            btnAdicionarItem = new Button { Name = "btnAdicionarItem", Text = "+ Adicionar", Location = new Point(440, 93), Width = 120, Height = 26, BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            lblItens = new Label { Text = "Itens da Venda:", Location = new Point(20, 135), AutoSize = true };
            dgvItens = new DataGridView
            {
                Name = "dgvItens",
                Location = new Point(20, 155),
                Size = new Size(540, 190),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            btnRemoverItem = new Button { Name = "btnRemoverItem", Text = "Remover Item", Location = new Point(20, 360), Width = 120, Height = 35 };

            lblTextoTotal = new Label { Text = "Total:", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(220, 366), AutoSize = true };
            lblTotal = new Label { Name = "lblTotal", Text = "R$ 0,00", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkGreen, Location = new Point(275, 366), AutoSize = true };

            btnFinalizarVenda = new Button { Name = "btnFinalizarVenda", Text = "Finalizar Venda", Location = new Point(410, 358), Width = 150, Height = 38, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            ClientSize = new Size(580, 415);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Registro de Venda (PDV)";
            Controls.AddRange(new Control[] { lblCliente, cmbCliente, lblProduto, cmbProduto, lblQtd, txtQuantidade, btnAdicionarItem, lblItens, dgvItens, btnRemoverItem, lblTextoTotal, lblTotal, btnFinalizarVenda });
        }
    }
}