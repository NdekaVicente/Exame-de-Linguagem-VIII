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
    public partial class FrmHistoricoClientes : Form

    {
        private readonly ClienteRepository clienteRepository = new();
        private readonly ReservaRepository reservaRepository = new();

        public FrmHistoricoClientes()
        {
            InitializeComponent();
        }

        private void FrmHistoricoClientes_Load(object sender, EventArgs e)
        {
            CarregarClientes();

        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            int idCliente =
          Convert.ToInt32(cmbCliente.SelectedValue);

            dgvHistorico.DataSource =
                reservaRepository.HistoricoPorCliente(idCliente);
        }
        private void CarregarClientes()
        {
            cmbCliente.DataSource =
                clienteRepository.ListarTodos();

            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "IdCliente";
        }

    }
}
