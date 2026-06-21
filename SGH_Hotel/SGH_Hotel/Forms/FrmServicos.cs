using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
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
    public partial class FrmServicos : Form
    {
        private readonly ItemServicoRepository repository = new();
        private readonly EstadiaRepository estadiaRepository = new();

        public FrmServicos()
        {
            InitializeComponent();
        }

        private void FrmServicos_Load(object sender, EventArgs e)
        {
            CarregarEstadias();

            cmbServico.Items.Add("Restaurante");
            cmbServico.Items.Add("Lavandaria");
            cmbServico.Items.Add("Mini Bar");
            cmbServico.Items.Add("Internet Premium");
            cmbServico.Items.Add("Transporte");

            cmbServico.SelectedIndex = 0;

            CarregarServicos();
        }

        private void CarregarEstadias()
        {
            cmbEstadia.DataSource = estadiaRepository.ListarTodas();
            cmbEstadia.DisplayMember = "IdEstadia";
            cmbEstadia.ValueMember = "IdEstadia";
        }

        private void CarregarServicos()
        {
            if (cmbEstadia.SelectedValue == null)
                return;

            try
            {
                int idEstadia = Convert.ToInt32(cmbEstadia.SelectedValue);

                dgvServicos.DataSource = null;
                dgvServicos.DataSource = repository.ListarPorEstadia(idEstadia);
            }
            catch
            {
                // Ignora erro durante carregamento inicial
            }
        }

        private void cmbServico_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbServico.Text)
            {
                case "Restaurante":
                    txtPreco.Text = "5000";
                    break;

                case "Lavandaria":
                    txtPreco.Text = "3000";
                    break;

                case "Mini Bar":
                    txtPreco.Text = "7000";
                    break;

                case "Internet Premium":
                    txtPreco.Text = "2500";
                    break;

                case "Transporte":
                    txtPreco.Text = "10000";
                    break;
            }
        }

        private void cmbEstadia_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarServicos();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                ItemServico servico = new ItemServico
                {
                    Descricao = cmbServico.Text,
                    Preco = Convert.ToDecimal(txtPreco.Text)
                };

                repository.Inserir(
                    Convert.ToInt32(cmbEstadia.SelectedValue),
                    servico);

                MessageBox.Show(Mensagens.SucessoGuardar);

                CarregarServicos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvServicos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Não colocar código aqui
        }
    }
}
