using SGH_Hotel.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SGH_Hotel.Services;

namespace SGH_Hotel.Forms
{
    public partial class FrmDashboard : Form
    {
        private readonly ClienteRepository clienteRepository = new();
        private readonly QuartoRepository quartoRepository = new();
        private readonly ReservaRepository reservaRepository = new();
        private readonly FacturaRepository facturaRepository = new();
        private readonly GestorHotel gestor = new();

        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            CarregarDashboard();

            lblTaxaOcupacao.Text =
                gestor.ObterTaxaOcupacao().ToString("N2") + "%";

        }
        private void CarregarDashboard()
        {
            lblTotalQuartos.Text =
       gestor.ObterTotalQuartos().ToString();

            lblDisponiveis.Text =
      gestor.ObterQuartosDisponiveis().ToString();

            lblOcupados.Text =
                gestor.ObterQuartosOcupados().ToString();

            lblClientes.Text =
                gestor.ObterTotalClientes().ToString();

            lblReservas.Text =
                gestor.ObterTotalReservas().ToString();

            lblFacturacao.Text =
                gestor.ObterFacturacaoHoje().ToString("N2") + " Kz";

            lblTaxaOcupacao.Text =
                gestor.ObterTaxaOcupacao().ToString("N2") + "%";
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            
        }
    }
}
