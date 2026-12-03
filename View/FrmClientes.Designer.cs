using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId, lblNome, lblCpf, lblTelefone, lblPesquisa;
        private TextBox txtId, txtNome, txtCpf, txtTelefone, txtPesquisa;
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

            lblNome = new Label { Text = "Nome do Cliente:", Location = new Point(95, 20), AutoSize = true };
            txtNome = new TextBox { Name = "txtNome", Location = new Point(95, 40), Width = 385 };

            lblCpf = new Label { Text = "CPF:", Location = new Point(20, 75), AutoSize = true };
            txtCpf = new TextBox { Name = "txtCpf", Location = new Point(20, 95), Width = 220 };

            lblTelefone = new Label { Text = "Telefone:", Location = new Point(260, 75), AutoSize = true };
            txtTelefone = new TextBox { Name = "txtTelefone", Location = new Point(260, 95), Width = 220 };

            btnSalvar = new Button { Name = "btnSalvar", Text = "Salvar", Location = new Point(20, 135), Width = 105, Height = 30, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar = new Button { Name = "btnEditar", Text = "Editar", Location = new Point(135, 135), Width = 105, Height = 30 };
            btnExcluir = new Button { Name = "btnExcluir", Text = "Excluir", Location = new Point(250, 135), Width = 105, Height = 30 };
            btnLimpar = new Button { Name = "btnLimpar", Text = "Limpar", Location = new Point(365, 135), Width = 115, Height = 30 };

            lblPesquisa = new Label { Text = "Pesquisar:", Location = new Point(20, 180), AutoSize = true };
            txtPesquisa = new TextBox { Name = "txtPesquisa", Location = new Point(85, 177), Width = 395 };

            dgvDados = new DataGridView
            {
                Name = "dgvDados",
                Location = new Point(20, 210),
                Size = new Size(460, 200),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            ClientSize = new Size(500, 430);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Gerenciar Clientes";
            Controls.AddRange(new Control[] { lblId, txtId, lblNome, txtNome, lblCpf, txtCpf, lblTelefone, txtTelefone, btnSalvar, btnEditar, btnExcluir, btnLimpar, lblPesquisa, txtPesquisa, dgvDados });
        }
    }
}