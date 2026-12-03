using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmEstoque
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblProduto, lblTipo, lblQuantidade, lblHistorico;
        private ComboBox cmbProduto, cmbTipo;
        private TextBox txtQuantidade;
        private Button btnRegistrar;
        private DataGridView dgvMovimentacoes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblProduto = new Label { Text = "Produto:", Location = new Point(20, 20), AutoSize = true };
            cmbProduto = new ComboBox { Name = "cmbProduto", Location = new Point(20, 40), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };

            lblTipo = new Label { Text = "Tipo:", Location = new Point(295, 20), AutoSize = true };
            cmbTipo = new ComboBox { Name = "cmbTipo", Location = new Point(295, 40), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipo.Items.AddRange(new object[] { "ENTRADA", "SAIDA" });

            lblQuantidade = new Label { Text = "Quantidade:", Location = new Point(430, 20), AutoSize = true };
            txtQuantidade = new TextBox { Name = "txtQuantidade", Location = new Point(430, 40), Width = 110 };

            btnRegistrar = new Button { Name = "btnRegistrar", Text = "Registrar Movimentação", Location = new Point(20, 75), Width = 520, Height = 32, BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            lblHistorico = new Label { Text = "Histórico de Movimentações:", Location = new Point(20, 120), AutoSize = true };
            dgvMovimentacoes = new DataGridView
            {
                Name = "dgvMovimentacoes",
                Location = new Point(20, 140),
                Size = new Size(520, 220),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            ClientSize = new Size(560, 380);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Controle e Movimentação de Estoque";
            Controls.AddRange(new Control[] { lblProduto, cmbProduto, lblTipo, cmbTipo, lblQuantidade, txtQuantidade, btnRegistrar, lblHistorico, dgvMovimentacoes });
        }
    }
}