using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using SGH_Hotel.Utils;

namespace SGH_Hotel.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UtilizadorRepository repository = new();
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                Utilizador utilizador = repository.Login(
                    txtUtilizador.Text.Trim(),
                    txtSenha.Text.Trim());

                if (utilizador == null)
                {

                    MessageBox.Show(
     "Utilizador ou palavra-passe inválidos.",
     "Aviso",
     MessageBoxButtons.OK,
     MessageBoxIcon.Warning
 );

                    txtSenha.Clear();
                    txtSenha.Focus();
                    return;
                }

                // Guardar sessão
                Sessao.IdUtilizador = utilizador.IdUtilizador;
                Sessao.Nome = utilizador.Nome;
                Sessao.Perfil = utilizador.Perfil;

                MessageBox.Show(
                    "Bem-vindo " + utilizador.Nome,
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                FrmPrincipal frm = new FrmPrincipal();

                frm.Show();

                this.Hide();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

