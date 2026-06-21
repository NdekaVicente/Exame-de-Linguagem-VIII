using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SGH_Hotel.Models;
using SGH_Hotel.Repositories;

namespace SGH_Hotel.Forms
{
    public partial class FrmUtilizadores : Form
    {
        private readonly UtilizadorRepository repository = new();

        private int idUtilizadorSelecionado = 0;
        public FrmUtilizadores()
        {
            InitializeComponent();
        }

        private void FrmUtilizadores_Load(object sender, EventArgs e)
        {
            cmbPerfil.Items.Clear();

            cmbPerfil.Items.Add("Administrador");
            cmbPerfil.Items.Add("Recepcionista");

            cmbPerfil.SelectedIndex = 0;

            CarregarUtilizadores();

        }
        private void CarregarUtilizadores()
        {
            dgvUtilizadores.DataSource = null;

            dgvUtilizadores.DataSource = repository.ListarTodos();

            dgvUtilizadores.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void Limpar()
        {
            txtNome.Clear();

            txtUtilizador.Clear();

            txtSenha.Clear();

            cmbPerfil.SelectedIndex = 0;

            idUtilizadorSelecionado = 0;

            txtNome.Focus();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Utilizador utilizador = new Utilizador
                {
                    Nome = txtNome.Text,
                    UtilizadorLogin = txtUtilizador.Text,
                    PalavraPasse = txtSenha.Text,
                    Perfil = cmbPerfil.Text
                };

                repository.Inserir(utilizador);

                MessageBox.Show(
                    "Utilizador registado com sucesso!");

                Limpar();

                CarregarUtilizadores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Utilizador utilizador = new Utilizador
                {
                    IdUtilizador = idUtilizadorSelecionado,
                    Nome = txtNome.Text,
                    UtilizadorLogin = txtUtilizador.Text,
                    PalavraPasse = txtSenha.Text,
                    Perfil = cmbPerfil.Text
                };

                repository.Actualizar(utilizador);

                MessageBox.Show(
                    "Utilizador actualizado com sucesso!");

                Limpar();

                CarregarUtilizadores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idUtilizadorSelecionado == 0)
            {
                MessageBox.Show(
                    "Seleccione um utilizador.");

                return;
            }

            if (MessageBox.Show(
                "Deseja eliminar este utilizador?",
                "Confirmação",
                MessageBoxButtons.YesNo)
                == DialogResult.Yes)
            {
                repository.Eliminar(idUtilizadorSelecionado);

                MessageBox.Show(
                    "Utilizador eliminado.");

                Limpar();

                CarregarUtilizadores();
            }
        }

        private void dgvUtilizadores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow linha =
                dgvUtilizadores.Rows[e.RowIndex];

            idUtilizadorSelecionado =
                Convert.ToInt32(linha.Cells["IdUtilizador"].Value);

            txtNome.Text =
                linha.Cells["Nome"].Value.ToString();

            txtUtilizador.Text =
                linha.Cells["UtilizadorLogin"].Value.ToString();

            txtSenha.Text =
                linha.Cells["PalavraPasse"].Value.ToString();

            cmbPerfil.Text =
                linha.Cells["Perfil"].Value.ToString();
        }
    }
}
