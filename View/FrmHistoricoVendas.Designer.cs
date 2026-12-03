using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmHistoricoVendas
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblInicio, lblFim, lblFaturamento;
        private DateTimePicker dtpInicio, dtpFim;
        private Button btnFiltrar;
        private DataGridView dgvVendas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblInicio = new Label { Text = "Data Início:", Location = new Point(20, 20), AutoSize = true };
            dtpInicio = new DateTimePicker { Name = "dtpInicio", Location = new Point(20, 40), Width = 160, Format = DateTimePickerFormat.Short };

            lblFim = new Label { Text = "Data Fim:", Location = new Point(200, 20), AutoSize = true };
            dtpFim = new DateTimePicker { Name = "dtpFim", Location = new Point(200, 40), Width = 160, Format = DateTimePickerFormat.Short };

            btnFiltrar = new Button { Name = "btnFiltrar", Text = "Filtrar Relatório", Location = new Point(380, 38), Width = 180, Height = 26, BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            dgvVendas = new DataGridView
            {
                Name = "dgvVendas",
                Location = new Point(20, 80),
                Size = new Size(540, 250),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            lblFaturamento = new Label { Name = "lblFaturamento", Text = "Total no Período: R$ 0,00", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkGreen, Location = new Point(20, 345), AutoSize = true };

            ClientSize = new Size(580, 390);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Histórico e Relatório de Vendas";
            Controls.AddRange(new Control[] { lblInicio, dtpInicio, lblFim, dtpFim, btnFiltrar, dgvVendas, lblFaturamento });
        }
    }
}