using System;
using System.Linq;
using System.Windows.Forms;
using SistemaPapelaria.DAO;

namespace SistemaPapelaria.View
{
    public partial class FrmHistoricoVendas : Form
    {
        VendaDAO dao = new VendaDAO();

        public FrmHistoricoVendas()
        {
            InitializeComponent();
            btnFiltrar.Click += (s, e) => Filtrar();

            dtpInicio.Value = DateTime.Today.AddDays(-30);
            dtpFim.Value = DateTime.Today;
            Filtrar();
        }

        private void Filtrar()
        {
            var vendas = dao.ListarPorPeriodo(dtpInicio.Value, dtpFim.Value);
            dgvVendas.DataSource = vendas;
            lblFaturamento.Text = "Total no Período: " + vendas.Sum(v => v.ValorTotal).ToString("C2");
        }
    }
}