using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using SGH_Hotel.Utils;
using System;
using System.Windows.Forms;

namespace SGH_Hotel.Forms
{
    public partial class FrmClientes : Form
    {
        // Variáveis da classe
        private readonly ClienteRepository repository = new();

        private int idClienteSelecionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void CarregarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = repository.ListarTodos();
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtBI.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtNacionalidade.Clear();

            idClienteSelecionado = 0;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Validador.CampoVazio(txtNome.Text))

            {
                MessageBox.Show(Mensagens.CamposObrigatorios);
                return;
            }
            if (!Validador.EmailValido(txtEmail.Text))
            {
                MessageBox.Show(Mensagens.EmailInvalido);
                txtEmail.Focus();
                return;
            }

            Cliente cliente = new()
            {
                Nome = txtNome.Text,
                BI = txtBI.Text,
                Telefone = txtTelefone.Text,
                Email = txtEmail.Text,
                Nacionalidade = txtNacionalidade.Text
            };

            repository.Inserir(cliente);

            MessageBox.Show(Mensagens.SucessoGuardar);

            CarregarClientes();

            LimparCampos();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvClientes.Rows[e.RowIndex];

                idClienteSelecionado =
                    Convert.ToInt32(row.Cells["IdCliente"].Value);

                txtNome.Text =
                    row.Cells["Nome"].Value.ToString();

                txtBI.Text =
                    row.Cells["BI"].Value.ToString();

                txtTelefone.Text =
                    row.Cells["Telefone"].Value.ToString();

                txtEmail.Text =
                    row.Cells["Email"].Value.ToString();

                txtNacionalidade.Text =
                    row.Cells["Nacionalidade"].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Seleccione um cliente.");
                return;
            }

            Cliente cliente = new()
            {
                IdCliente = idClienteSelecionado,
                Nome = txtNome.Text,
                BI = txtBI.Text,
                Telefone = txtTelefone.Text,
                Email = txtEmail.Text,
                Nacionalidade = txtNacionalidade.Text
            };

            repository.Actualizar(cliente);

            MessageBox.Show(Mensagens.SucessoEditar);

            CarregarClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Seleccione um cliente.");
                return;
            }

            DialogResult resposta =
    MessageBox.Show(
        Mensagens.ConfirmarEliminar,
        "Confirmação",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (resposta == DialogResult.No)
                return;

            repository.Eliminar(idClienteSelecionado);

            MessageBox.Show(Mensagens.SucessoEliminar);

            CarregarClientes();

            LimparCampos();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();

        }
    }
}
