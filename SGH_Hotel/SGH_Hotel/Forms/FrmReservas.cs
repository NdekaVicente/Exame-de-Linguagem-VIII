using SGH_Hotel.Enums;
using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using SGH_Hotel.Services;
using SGH_Hotel.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SGH_Hotel.Forms
{
    public partial class FrmReservas : Form

    {
        private readonly ReservaRepository repository = new();
        private readonly ReservaService service = new();

        private readonly ClienteRepository clienteRepository = new();
        private readonly QuartoRepository quartoRepository = new();

        private int idReservaSelecionada = 0;
        public FrmReservas()
        {
            InitializeComponent();
        }

        private void FrmReservas_Load(object sender, EventArgs e)
        {
            CarregarClientes();
            CarregarQuartos();
            CarregarEstados();
            CarregarReservas();

        }
        private void CarregarClientes()
        {
            cmbCliente.DataSource = clienteRepository.ListarTodos();

            cmbCliente.DisplayMember = "Nome";

            cmbCliente.ValueMember = "IdCliente";
        }
        private void CarregarQuartos()
        {
            cmbQuarto.DataSource = quartoRepository.ListarTodos();

            cmbQuarto.DisplayMember = "Numero";

            cmbQuarto.ValueMember = "IdQuarto";
        }
        private void CarregarEstados()
        {
            cmbEstado.DataSource =
                Enum.GetValues(typeof(EstadoReserva));
        }
        private void CarregarReservas()
        {
            dgvReservas.DataSource = null;

            dgvReservas.DataSource =
                repository.ListarTodos();
        }
        private void LimparCampos()
        {
            idReservaSelecionada = 0;

            cmbCliente.SelectedIndex = 0;

            cmbQuarto.SelectedIndex = 0;

            cmbEstado.SelectedIndex = 0;

            dtpEntrada.Value = DateTime.Today;

            dtpSaida.Value = DateTime.Today.AddDays(1);
        }

        private void btnReservar_Click(object sender, EventArgs e)
        {
            try
            {
                Reserva reserva = new()
                {
                    IdCliente =
                        Convert.ToInt32(cmbCliente.SelectedValue),

                    IdQuarto =
                        Convert.ToInt32(cmbQuarto.SelectedValue),

                    DataEntrada = dtpEntrada.Value,

                    DataSaida = dtpSaida.Value,

                    Estado =
                        (EstadoReserva)cmbEstado.SelectedItem
                };

                service.CriarReserva(reserva);

                MessageBox.Show(Mensagens.SucessoReserva);

                CarregarReservas();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idReservaSelecionada == 0)
            {
                MessageBox.Show("Seleccione uma reserva.");
                return;
            }

            Reserva reserva = new()
            {
                IdReserva = idReservaSelecionada,

                IdCliente =
                    Convert.ToInt32(cmbCliente.SelectedValue),

                IdQuarto =
                    Convert.ToInt32(cmbQuarto.SelectedValue),

                DataEntrada = dtpEntrada.Value,

                DataSaida = dtpSaida.Value,

                Estado =
                    (EstadoReserva)cmbEstado.SelectedItem
            };

            repository.Actualizar(reserva);

            MessageBox.Show(Mensagens.SucessoEditar);

            CarregarReservas();

            LimparCampos();
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            if (idReservaSelecionada == 0)
            {
                MessageBox.Show(Mensagens.SelecioneRegisto);

                return;
            }

            repository.CancelarReserva(
                idReservaSelecionada);

            MessageBox.Show(Mensagens.SucessoCancelarReserva);

            CarregarReservas();

            LimparCampos();
        }

        private void dgvReservasGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvReservas.Rows[e.RowIndex];

                idReservaSelecionada =
                    Convert.ToInt32(
                        row.Cells["IdReserva"].Value);

                cmbCliente.SelectedValue =
                    row.Cells["IdCliente"].Value;

                cmbQuarto.SelectedValue =
                    row.Cells["IdQuarto"].Value;

                dtpEntrada.Value =
                    Convert.ToDateTime(
                        row.Cells["DataEntrada"].Value);

                dtpSaida.Value =
                    Convert.ToDateTime(
                        row.Cells["DataSaida"].Value);

                cmbEstado.Text =
                    row.Cells["Estado"].Value.ToString();
            }
        }

        private void dtpSaida_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}


