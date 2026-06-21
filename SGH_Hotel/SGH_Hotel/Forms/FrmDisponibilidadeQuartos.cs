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
    public partial class FrmDisponibilidadeQuartos : Form
    {
        private readonly QuartoRepository repository = new();

        public FrmDisponibilidadeQuartos()
        {
            InitializeComponent();
        }

        private void FrmDisponibilidadeQuartos_Load(object sender, EventArgs e)
        {
            dgvQuartos.AutoGenerateColumns = true;

            dgvQuartos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvQuartos.MultiSelect = false;

            dgvQuartos.ReadOnly = true;

            dgvQuartos.AllowUserToAddRows = false;

            dgvQuartos.AllowUserToDeleteRows = false;

            dgvQuartos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            CarregarQuartosDisponiveis();

        }

        // private void btnatualizar_Click(object sender, EventArgs e)
        //{

        // }
        private void CarregarQuartosDisponiveis()
        {
            var lista = repository.ListarTodos();

            MessageBox.Show(
                "Total de quartos encontrados: " +
                lista.Count);

            dgvQuartos.DataSource = null;
            dgvQuartos.DataSource = lista;
            lblTotal.Text = lista.Count.ToString();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void dgvQuartos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
