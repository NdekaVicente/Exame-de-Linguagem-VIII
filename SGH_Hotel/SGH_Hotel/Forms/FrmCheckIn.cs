using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SGH_Hotel.Utils;

namespace SGH_Hotel.Forms
{
    public partial class FrmCheckIn : Form
    {
        private readonly ReservaRepository reservaRepository = new();
        private readonly EstadiaRepository estadiaRepository = new();
        private readonly QuartoRepository quartoRepository = new();
        public FrmCheckIn()
        {
            InitializeComponent();
        }

        private void FrmCheckIn_Load(object sender, EventArgs e)
        {
            CarregarReservas();

            CarregarEstadias();

        }
        private void CarregarReservas()
        {
            cmbReserva.DataSource =
                reservaRepository.ListarTodos();

            cmbReserva.DisplayMember =
                "IdReserva";

            cmbReserva.ValueMember =
                "IdReserva";
        }
        private void CarregarEstadias()
        {
            dgvEstadias.DataSource = null;

            dgvEstadias.DataSource =
                estadiaRepository.ListarTodas();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            try
            {
                int idReserva = Convert.ToInt32(cmbReserva.SelectedValue);

                Reserva reserva = reservaRepository.ObterPorId(idReserva);

                if (reserva == null)
                {
                    MessageBox.Show("Reserva não encontrada.");
                    return;
                }

                Estadia estadia = new Estadia
                {
                    IdReserva = idReserva,
                    DataCheckIn = DateTime.Now
                };

                estadiaRepository.Inserir(estadia);

                reservaRepository.IniciarReserva(idReserva);

                quartoRepository.AlterarDisponibilidade(
                    reserva.IdQuarto,
                    false);

                MessageBox.Show(Mensagens.SucessoCheckIn);

                CarregarEstadias();
            }
            catch (Exception)
            {
                MessageBox.Show(Mensagens.ErroCheckIn);
            }
        }

        private void cmbReserva_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

