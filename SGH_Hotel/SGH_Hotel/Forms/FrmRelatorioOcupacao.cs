using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SGH_Hotel.Repositories;

namespace SGH_Hotel.Forms
{
    public partial class FrmRelatorioOcupacao : Form
    {
        private readonly ReservaRepository reservaRepository = new();
        private readonly QuartoRepository quartoRepository = new();
        public FrmRelatorioOcupacao()
        {
            InitializeComponent();
        }

        private void FrmRelatorioOcupacao_Load(object sender, EventArgs e)
        {

        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            DataTable dt = reservaRepository.RelatorioOcupacao(
        dtpInicio.Value.Date,
        dtpFim.Value.Date);

            dgvRelatorio.DataSource = dt;

            int totalQuartos = quartoRepository.TotalQuartos();

            int ocupados = dt.Rows.Count;

            double percentagem = totalQuartos == 0
                ? 0
                : (double)ocupados / totalQuartos * 100;

            lblPercentagem.Text =
                $"Ocupação: {percentagem:F2}%";
        }
    }
}
