namespace SGH_Hotel
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            dashboardToolStripMenuItem = new ToolStripMenuItem();
            menuClientes = new ToolStripMenuItem();
            menuQuartos = new ToolStripMenuItem();
            operaçõesToolStripMenuItem = new ToolStripMenuItem();
            menuReservas = new ToolStripMenuItem();
            menuCheckIn = new ToolStripMenuItem();
            menuServicos = new ToolStripMenuItem();
            menuCheckOut = new ToolStripMenuItem();
            relatóriosToolStripMenuItem = new ToolStripMenuItem();
            menuHistorico = new ToolStripMenuItem();
            menuOcupacao = new ToolStripMenuItem();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            menuUtilizadores = new ToolStripMenuItem();
            menuDisponibilidade = new ToolStripMenuItem();
            monitorDeReservas = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            lblUtilizador = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.MenuHighlight;
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, operaçõesToolStripMenuItem, relatóriosToolStripMenuItem, sistemaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1350, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dashboardToolStripMenuItem, menuClientes, menuQuartos });
            cadastrosToolStripMenuItem.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(95, 24);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // dashboardToolStripMenuItem
            // 
            dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            dashboardToolStripMenuItem.Size = new Size(158, 24);
            dashboardToolStripMenuItem.Text = "Dashboard";
            dashboardToolStripMenuItem.Click += dashboardToolStripMenuItem_Click_1;
            // 
            // menuClientes
            // 
            menuClientes.Name = "menuClientes";
            menuClientes.Size = new Size(158, 24);
            menuClientes.Text = " Clientes";
            menuClientes.Click += menuClientes_Click;
            // 
            // menuQuartos
            // 
            menuQuartos.Name = "menuQuartos";
            menuQuartos.Size = new Size(158, 24);
            menuQuartos.Text = "Quartos";
            menuQuartos.Click += menuQuartos_Click;
            // 
            // operaçõesToolStripMenuItem
            // 
            operaçõesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuReservas, menuCheckIn, menuServicos, menuCheckOut });
            operaçõesToolStripMenuItem.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            operaçõesToolStripMenuItem.Name = "operaçõesToolStripMenuItem";
            operaçõesToolStripMenuItem.Size = new Size(96, 24);
            operaçõesToolStripMenuItem.Text = "Operações";
            // 
            // menuReservas
            // 
            menuReservas.Name = "menuReservas";
            menuReservas.Size = new Size(157, 24);
            menuReservas.Text = "Reservas";
            menuReservas.Click += menuReservas_Click;
            // 
            // menuCheckIn
            // 
            menuCheckIn.Name = "menuCheckIn";
            menuCheckIn.Size = new Size(157, 24);
            menuCheckIn.Text = "Check-In";
            menuCheckIn.Click += menuCheckIn_Click;
            // 
            // menuServicos
            // 
            menuServicos.Name = "menuServicos";
            menuServicos.Size = new Size(157, 24);
            menuServicos.Text = "Serviços";
            menuServicos.Click += menuServicos_Click;
            // 
            // menuCheckOut
            // 
            menuCheckOut.Name = "menuCheckOut";
            menuCheckOut.Size = new Size(157, 24);
            menuCheckOut.Text = "Check-Out";
            menuCheckOut.Click += menuCheckOut_Click;
            // 
            // relatóriosToolStripMenuItem
            // 
            relatóriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuHistorico, menuOcupacao });
            relatóriosToolStripMenuItem.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            relatóriosToolStripMenuItem.Name = "relatóriosToolStripMenuItem";
            relatóriosToolStripMenuItem.Size = new Size(96, 24);
            relatóriosToolStripMenuItem.Text = "Relatórios";
            // 
            // menuHistorico
            // 
            menuHistorico.Name = "menuHistorico";
            menuHistorico.Size = new Size(209, 24);
            menuHistorico.Text = "Histórico Clientes";
            menuHistorico.Click += menuHistorico_Click;
            // 
            // menuOcupacao
            // 
            menuOcupacao.Name = "menuOcupacao";
            menuOcupacao.Size = new Size(209, 24);
            menuOcupacao.Text = " Ocupação";
            menuOcupacao.Click += menuOcupacao_Click;
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuUtilizadores, menuDisponibilidade, monitorDeReservas, sairToolStripMenuItem });
            sistemaToolStripMenuItem.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(80, 24);
            sistemaToolStripMenuItem.Text = "Sistema";
            sistemaToolStripMenuItem.Click += sistemaToolStripMenuItem_Click;
            // 
            // menuUtilizadores
            // 
            menuUtilizadores.Name = "menuUtilizadores";
            menuUtilizadores.Size = new Size(226, 24);
            menuUtilizadores.Text = "Utilizadores";
            menuUtilizadores.Click += menuUtilizadores_Click;
            // 
            // menuDisponibilidade
            // 
            menuDisponibilidade.Name = "menuDisponibilidade";
            menuDisponibilidade.Size = new Size(226, 24);
            menuDisponibilidade.Text = "Quartos Disponíveis";
            menuDisponibilidade.Click += menuDisponibilidade_Click;
            // 
            // monitorDeReservas
            // 
            monitorDeReservas.Name = "monitorDeReservas";
            monitorDeReservas.Size = new Size(226, 24);
            monitorDeReservas.Text = "Quartos Reservados";
            monitorDeReservas.Click += monitorDeReservas_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(226, 24);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSalmon;
            button1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(1275, 47);
            button1.Name = "button1";
            button1.Size = new Size(75, 29);
            button1.TabIndex = 10;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblUtilizador
            // 
            lblUtilizador.AutoSize = true;
            lblUtilizador.BackColor = Color.Gainsboro;
            lblUtilizador.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUtilizador.Location = new Point(1028, 28);
            lblUtilizador.Name = "lblUtilizador";
            lblUtilizador.Size = new Size(84, 20);
            lblUtilizador.TabIndex = 1;
            lblUtilizador.Text = "Utilizador";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1350, 699);
            Controls.Add(button1);
            Controls.Add(lblUtilizador);
            Controls.Add(menuStrip1);
            ImeMode = ImeMode.On;
            IsMdiContainer = true;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPrincipal";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem menuClientes;
        private ToolStripMenuItem menuQuartos;
        private ToolStripMenuItem operaçõesToolStripMenuItem;
        private ToolStripMenuItem menuReservas;
        private ToolStripMenuItem menuCheckIn;
        private ToolStripMenuItem menuServicos;
        private ToolStripMenuItem menuCheckOut;
        private ToolStripMenuItem relatóriosToolStripMenuItem;
        private ToolStripMenuItem menuHistorico;
        private ToolStripMenuItem menuOcupacao;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem menuUtilizadores;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem dashboardToolStripMenuItem;
        private ToolStripMenuItem menuDisponibilidade;
        private Button button1;
        private Label lblUtilizador;
        private ToolStripMenuItem monitorDeReservas;
    }
}
