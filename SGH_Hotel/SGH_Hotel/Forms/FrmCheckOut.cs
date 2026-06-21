using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using SGH_Hotel.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SGH_Hotel.Utils;
using Microsoft.Data.SqlClient;

namespace SGH_Hotel.Forms
{
    public partial class FrmCheckOut : Form
    {
        private readonly EstadiaRepository estadiaRepository = new();
        private readonly ReservaRepository reservaRepository = new();
        private readonly QuartoRepository quartoRepository = new();
        private readonly ClienteRepository clienteRepository = new();
        private readonly ItemServicoRepository servicoRepository = new();
        private readonly FacturaRepository facturaRepository = new();
        private readonly PdfService pdfService = new();


        // Variáveis para guardar a factura gerada
        private Factura facturaGerada;
        private Cliente clienteActual;
        private Quarto quartoActual;
        private int noitesActual;

        public FrmCheckOut()
        {
            InitializeComponent();
        }

        private void FrmCheckOut_Load(object sender, EventArgs e)
        {

            cmbEstadia.DataSource =
        estadiaRepository.ListarTodas();

            cmbEstadia.DisplayMember = "IdEstadia";

            cmbEstadia.ValueMember = "IdEstadia";

        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            try
            {
                   int idEstadia = Convert.ToInt32(cmbEstadia.SelectedValue);

                // Buscar estadia
                Estadia estadia =
                    estadiaRepository.ObterPorId(idEstadia);

                if (estadia == null)
                {
                    MessageBox.Show("Estadia não encontrada.");
                    return;
                }

                if (estadia.DataCheckOut != null)
                {
                    MessageBox.Show("Esta estadia já foi finalizada.");
                    return;
                }

                // Buscar reserva
                Reserva reserva =
                    reservaRepository.ObterPorId(estadia.IdReserva);

                if (reserva == null)
                {
                    MessageBox.Show("Reserva não encontrada.");
                    return;
                }
                // Buscar cliente
                Cliente cliente =
                    clienteRepository.ObterPorId(reserva.IdCliente);

                if (cliente == null)
                {
                    MessageBox.Show("Cliente não encontrado.");
                    return;
                }

                // Buscar quarto
                Quarto quarto =
                    quartoRepository.ObterPorId(reserva.IdQuarto);

                if (quarto == null)
                {
                    MessageBox.Show("Quarto não encontrado.");
                    return;
                }

                // Calcular noites
                int noites =
                    (DateTime.Now.Date - reserva.DataEntrada.Date).Days;

                if (noites <= 0)
                    noites = 1;

                decimal totalNoites =
                    noites * quarto.PrecoNoite;

                // Total dos serviços
                decimal totalServicos =
                    servicoRepository.TotalServicos(idEstadia);


                // Subtotal
                decimal subtotal =
                    totalNoites + totalServicos;

                // IVA 14%
                decimal iva =
                    subtotal * 0.14m;

                // Total
                decimal totalPagar =
                    subtotal + iva;

                // Criar factura
                Factura factura = new Factura
                {
                    IdEstadia = idEstadia,
                    TotalNoites = totalNoites,
                    TotalServicos = totalServicos,
                    IVA = iva,
                    TotalPagar = totalPagar,
                    DataEmissao = DateTime.Now
                };

                facturaRepository.Inserir(factura);

                btnCheckOut.Enabled = false;

                // Guardar os dados para o PDF
                facturaGerada = factura;
                clienteActual = cliente;
                quartoActual = quarto;
                noitesActual = noites;

                // Actualiza a DataCheckOut
                estadiaRepository.RegistarCheckOut(idEstadia);

                // Finaliza a reserva
                reservaRepository.FinalizarReserva(reserva.IdReserva);

                // Liberta o quarto
                quartoRepository.AlterarDisponibilidade(
                    quarto.IdQuarto,
                    true);

                MessageBox.Show(Mensagens.SucessoCheckOut);

                // Mostrar factura
                txtFactura.Clear();

                txtFactura.AppendText("========== FACTURA ==========\r\n");
                txtFactura.AppendText($"Estadia: {idEstadia}\r\n");
                txtFactura.AppendText($"Quarto: {quarto.Numero}\r\n");
                txtFactura.AppendText($"Noites: {noites}\r\n");
                txtFactura.AppendText($"Hospedagem: {totalNoites:N2} Kz\r\n");
                txtFactura.AppendText($"Serviços: {totalServicos:N2} Kz\r\n");
                txtFactura.AppendText($"IVA (14%): {iva:N2} Kz\r\n");
                txtFactura.AppendText("-----------------------------\r\n");
                txtFactura.AppendText($"TOTAL: {totalPagar:N2} Kz\r\n");
                txtFactura.AppendText("=============================\r\n");

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(Mensagens.ErroSistema);
            }

        }
        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (facturaGerada == null)
            {
                MessageBox.Show(Mensagens.RealizarCheckOutPrimeiro);
                return;
            }

            pdfService.GerarFactura(
                facturaGerada,
                clienteActual,
                quartoActual,
                noitesActual);
            MessageBox.Show(Mensagens.SucessoPDF);
        }

        private void txtFactura_TextChanged(object sender, EventArgs e)
        {

        }
        public void FazerCheckIn(int idReserva)
        {
            using (SqlConnection conn = ConexaoBD.ObterConexao())
            {
                conn.Open();

                string sql =
                @"UPDATE Reserva
          SET Estado='CheckIn'
          WHERE IdReserva=@Id";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Id", idReserva);

                cmd.ExecuteNonQuery();
            }

        }

    }
}

