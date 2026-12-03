using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmProdutos
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId, lblNome, lblPreco, lblEstoqueAtual, lblEstoqueMinimo, lblCategoria, lblPesquisa, lblFiltroCat;
        private TextBox txtId, txtNome, txtPreco, txtEstoqueAtual, txtEstoqueMinimo, txtPesquisa;
        private ComboBox cmbCategoria, cmbFiltroCategoria;
        private CheckBox chkEstoqueBaixo;
        private Button btnSalvar, btnEditar, btnExcluir, btnLimpar;
        private DataGridView dgvDados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblId = new Label { Text = "ID:", Location = new Point(20, 20), AutoSize = true };
            txtId = new TextBox { Name = "txtId", Location = new Point(20, 40), Width = 60, ReadOnly = true };

            lblNome = new Label { Text = "Nome do Produto:", Location = new Point(95, 20), AutoSize = true };
            txtNome = new TextBox { Name = "txtNome", Location = new Point(95, 40), Width = 280 };

            lblCategoria = new Label { Text = "Categoria:", Location = new Point(390, 20), AutoSize = true };
            cmbCategoria = new ComboBox { Name = "cmbCategoria", Location = new Point(390, 40), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };

            lblPreco = new Label { Text = "Preço (R$):", Location = new Point(20, 75), AutoSize = true };
            txtPreco = new TextBox { Name = "txtPreco", Location = new Point(20, 95), Width = 170 };

            lblEstoqueAtual = new Label { Text = "Estoque Atual:", Location = new Point(210, 75), AutoSize = true };
            txtEstoqueAtual = new TextBox { Name = "txtEstoqueAtual", Location = new Point(210, 95), Width = 170 };

            lblEstoqueMinimo = new Label { Text = "Estoque Mínimo:", Location = new Point(400, 75), AutoSize = true };
            txtEstoqueMinimo = new TextBox { Name = "txtEstoqueMinimo", Location = new Point(400, 95), Width = 180 };

            btnSalvar = new Button { Name = "btnSalvar", Text = "Salvar", Location = new Point(20, 135), Width = 130, Height = 30, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar = new Button { Name = "btnEditar", Text = "Editar", Location = new Point(160, 135), Width = 130, Height = 30 };
            btnExcluir = new Button { Name = "btnExcluir", Text = "Excluir", Location = new Point(300, 135), Width = 130, Height = 30 };
            btnLimpar = new Button { Name = "btnLimpar", Text = "Limpar", Location = new Point(440, 135), Width = 140, Height = 30 };

            lblPesquisa = new Label { Text = "Pesquisar:", Location = new Point(20, 182), AutoSize = true };
            txtPesquisa = new TextBox { Name = "txtPesquisa", Location = new Point(85, 179), Width = 180 };

            lblFiltroCat = new Label { Text = "Categoria:", Location = new Point(275, 182), AutoSize = true };
            cmbFiltroCategoria = new ComboBox { Name = "cmbFiltroCategoria", Location = new Point(340, 179), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };

            chkEstoqueBaixo = new CheckBox { Name = "chkEstoqueBaixo", Text = "Estoque Baixo", Location = new Point(480, 181), AutoSize = true };

            dgvDados = new DataGridView
            {
                Name = "dgvDados",
                Location = new Point(20, 215),
                Size = new Size(560, 210),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            ClientSize = new Size(600, 445);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Gerenciar Produtos";
            Controls.AddRange(new Control[] { lblId, txtId, lblNome, txtNome, lblCategoria, cmbCategoria, lblPreco, txtPreco, lblEstoqueAtual, txtEstoqueAtual, lblEstoqueMinimo, txtEstoqueMinimo, btnSalvar, btnEditar, btnExcluir, btnLimpar, lblPesquisa, txtPesquisa, lblFiltroCat, cmbFiltroCategoria, chkEstoqueBaixo, dgvDados });
        }
    }
}