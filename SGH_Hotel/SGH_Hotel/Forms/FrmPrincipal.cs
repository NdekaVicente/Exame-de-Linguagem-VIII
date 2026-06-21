using Org.BouncyCastle.Ocsp;
using SGH_Hotel.Forms;
using SGH_Hotel.Repositories;
using SGH_Hotel.Utils;

namespace SGH_Hotel
{
    public partial class FrmPrincipal : Form
    {
        private readonly DashboardRepository dashboardRepository = new();
        public FrmPrincipal()
        {
            InitializeComponent();
            //Transformar em MDI
            IsMdiContainer = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblUtilizador.Text =
            $"Utilizador: {Sessao.Nome} ({Sessao.Perfil})";

            ConfigurarPermissoes();


            ConfigurarPermissoes();
        }

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sessao.TerminarSessao();
        }
        private void ConfigurarPermissoes()
        {
            // Se for Administrador, tem acesso a tudo
            if (Sessao.Perfil == "Administrador")
                return;

            // Recepcionista, não tem acesso a:
            menuQuartos.Visible = false;

            relatóriosToolStripMenuItem.Visible = false;

            menuUtilizadores.Visible = false;

            dashboardToolStripMenuItem.Visible = false;

        }

        private void menuClientes_Click(object sender, EventArgs e)
        {

            FrmClientes frm = new FrmClientes();

            frm.MdiParent = this;

            frm.Show();


        }

        private void menuQuartos_Click(object sender, EventArgs e)
        {
            FrmQuartos frm = new FrmQuartos();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuReservas_Click(object sender, EventArgs e)
        {
            FrmReservas frm = new FrmReservas();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuCheckIn_Click(object sender, EventArgs e)
        {
            FrmCheckIn frm = new FrmCheckIn();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuServicos_Click(object sender, EventArgs e)
        {
            FrmServicos frm = new FrmServicos();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuCheckOut_Click(object sender, EventArgs e)
        {
            FrmCheckOut frm = new FrmCheckOut();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuHistorico_Click(object sender, EventArgs e)
        {
            FrmHistoricoClientes frm = new FrmHistoricoClientes();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuOcupacao_Click(object sender, EventArgs e)
        {
            FrmRelatorioOcupacao frm = new FrmRelatorioOcupacao();

            frm.MdiParent = this;

            frm.Show();
        }

        private void menuSair_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void sistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuUtilizadores_Click(object sender, EventArgs e)
        {
            FrmUtilizadores frm = new FrmUtilizadores();
            frm.ShowDialog();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmDashboard frm = new FrmDashboard();

            frm.MdiParent = this;

            frm.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult resposta =
    MessageBox.Show(
        Mensagens.ConfirmarSair,
        "Confirmação",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                Sessao.TerminarSessao();
                Application.Exit();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Sessao.TerminarSessao();

            FrmLogin login = new FrmLogin();
            login.Show();
            this.Close();
        }

        private void dashboardToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmDashboard fm = new FrmDashboard();
            fm.ShowDialog();
        }

        private void menuDisponibilidade_Click(object sender, EventArgs e)
        {
            FrmDisponibilidadeQuartos frm =
       new FrmDisponibilidadeQuartos();

            frm.MdiParent = this;

            frm.Show();
        }

        private void monitorDeReservas_Click(object sender, EventArgs e)
        {
            FrmMonitorReservas frm =
        new FrmMonitorReservas();

            frm.ShowDialog();
        }
    }
}

