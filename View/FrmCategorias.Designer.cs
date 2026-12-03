using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmCategorias
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId, lblNome, lblPesquisa;
        private TextBox txtId, txtNome, txtPesquisa;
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

            lblNome = new Label { Text = "Nome da Categoria:", Location = new Point(95, 20), AutoSize = true };
            txtNome = new TextBox { Name = "txtNome", Location = new Point(95, 40), Width = 345 };

            btnSalvar = new Button { Name = "btnSalvar", Text = "Salvar", Location = new Point(20, 75), Width = 95, Height = 30, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar = new Button { Name = "btnEditar", Text = "Editar", Location = new Point(125, 75), Width = 95, Height = 30 };
            btnExcluir = new Button { Name = "btnExcluir", Text = "Excluir", Location = new Point(230, 75), Width = 95, Height = 30 };
            btnLimpar = new Button { Name = "btnLimpar", Text = "Limpar", Location = new Point(335, 75), Width = 105, Height = 30 };

            lblPesquisa = new Label { Text = "Pesquisar:", Location = new Point(20, 120), AutoSize = true };
            txtPesquisa = new TextBox { Name = "txtPesquisa", Location = new Point(85, 117), Width = 355 };

            dgvDados = new DataGridView
            {
                Name = "dgvDados",
                Location = new Point(20, 150),
                Size = new Size(420, 200),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            ClientSize = new Size(460, 370);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Gerenciar Categorias";
            Controls.AddRange(new Control[] { lblId, txtId, lblNome, txtNome, btnSalvar, btnEditar, btnExcluir, btnLimpar, lblPesquisa, txtPesquisa, dgvDados });
        }
    }
}