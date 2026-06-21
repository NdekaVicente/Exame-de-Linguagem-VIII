using SGH_Hotel.Enums;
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
    public partial class FrmQuartos : Form
    {
        private readonly QuartoRepository repository = new();

        private int idQuartoSelecionado = 0;
        public FrmQuartos()
        {
            InitializeComponent();
        }

        private void dgvQuartos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvQuartos.Rows[e.RowIndex];

                idQuartoSelecionado =
                    Convert.ToInt32(row.Cells["IdQuarto"].Value);

                txtNumero.Text =
                    row.Cells["Numero"].Value.ToString();

                cmbTipo.Text =
                    row.Cells["Tipo"].Value.ToString();

                txtCapacidade.Text =
                    row.Cells["Capacidade"].Value.ToString();

                txtComodidades.Text =
                    row.Cells["Comodidades"].Value.ToString();

                txtPrecoNoite.Text =
                    row.Cells["PrecoNoite"].Value.ToString();

                txtAndar.Text =
                    row.Cells["Andar"].Value.ToString();

                chkDisponivel.Checked =
                    Convert.ToBoolean(row.Cells["Disponivel"].Value);
            }
        }
        private void CarregarQuartos()
        {
            dgvQuartos.DataSource = null;
            dgvQuartos.DataSource = repository.ListarTodos();
        }
        private void LimparCampos()
        {
            txtNumero.Clear();
            txtCapacidade.Clear();
            txtPrecoNoite.Clear();
            txtComodidades.Clear();
            txtAndar.Clear();

            chkDisponivel.Checked = false;

            cmbTipo.SelectedIndex = 0;

            idQuartoSelecionado = 0;
        }

        private void FrmQuartos_Load(object sender, EventArgs e)
        {
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoQuarto));

            CarregarQuartos();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Quarto quarto = new Quarto
            {
                Numero = Convert.ToInt32(txtNumero.Text),
                Tipo = (TipoQuarto)cmbTipo.SelectedItem,
                Capacidade = Convert.ToInt32(txtCapacidade.Text),
                Comodidades = txtComodidades.Text,
                PrecoNoite = Convert.ToDecimal(txtPrecoNoite.Text),
                Andar = Convert.ToInt32(txtAndar.Text),
                Disponivel = chkDisponivel.Checked
            };

            repository.Inserir(quarto);

            MessageBox.Show(Mensagens.SucessoGuardar);

            CarregarQuartos();

            LimparCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idQuartoSelecionado == 0)
            {
                MessageBox.Show(Mensagens.SelecioneRegisto);
                return;
            }

            Quarto quarto = new Quarto
            {
                IdQuarto = idQuartoSelecionado,
                Numero = Convert.ToInt32(txtNumero.Text),
                Tipo = (TipoQuarto)cmbTipo.SelectedItem,
                Capacidade = Convert.ToInt32(txtCapacidade.Text),
                Comodidades = txtComodidades.Text,
                PrecoNoite = Convert.ToDecimal(txtPrecoNoite.Text),
                Andar = Convert.ToInt32(txtAndar.Text),
                Disponivel = chkDisponivel.Checked
            };

            repository.Actualizar(quarto);

            MessageBox.Show(Mensagens.SucessoEditar);

            CarregarQuartos();

            LimparCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idQuartoSelecionado == 0)
            {
                MessageBox.Show("Seleccione um quarto.");
                return;
            }

            DialogResult resposta =
    MessageBox.Show(
        Mensagens.ConfirmarEliminar,
        "Confirmação",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);
            if (resposta == DialogResult.Yes)
            {
                repository.Eliminar(idQuartoSelecionado);

                MessageBox.Show(Mensagens.SucessoEliminar);

                CarregarQuartos();

                LimparCampos();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
    }
}


