using SGH_Hotel.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SGH_Hotel.Forms
{
    public partial class FrmMonitorReservas : Form
    {
        private readonly ReservaRepository
    reservaRepository =
    new ReservaRepository();
        public FrmMonitorReservas()
        {
            InitializeComponent();
        }

        private void FrmMonitorReservas_Load(object sender, EventArgs e)
        {
            dgvReservas.AllowUserToAddRows = false;
            CarregarReservas();
        }
        private void CarregarReservas()
        {
            dgvReservas.DataSource =
                reservaRepository.ObterMonitorReservas();

                    lblTotal.Text =
            "Total de Reservas: " +
            dgvReservas.RowCount.ToString();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarReservas();
        }

        private void dgvReservas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string estado =
       dgvReservas.Rows[e.RowIndex]
       .Cells["Estado"]
       .Value.ToString();

            if (estado == "Confirmada")
            {
                dgvReservas.Rows[e.RowIndex]
                    .DefaultCellStyle.BackColor =
                    Color.LightYellow;
            }
            else if (estado == "EmCurso")
            {
                dgvReservas.Rows[e.RowIndex]
                    .DefaultCellStyle.BackColor =
                    Color.LightSalmon;
            }
            else if (estado == "Finalizada")
            {
                dgvReservas.Rows[e.RowIndex]
                    .DefaultCellStyle.BackColor =
                    Color.LightGreen;
            }
            else if (estado == "Cancelada")
            {
                dgvReservas.Rows[e.RowIndex]
                    .DefaultCellStyle.BackColor =
                    Color.LightPink;
            }
        }
    }
}
