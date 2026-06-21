namespace SGH_Hotel.Forms
{
    partial class FrmRelatorioOcupacao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRelatorioOcupacao));
            label1 = new Label();
            label2 = new Label();
            dtpInicio = new DateTimePicker();
            dtpFim = new DateTimePicker();
            btnGerar = new Button();
            dgvRelatorio = new DataGridView();
            lblPercentagem = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 42);
            label1.Name = "label1";
            label1.Size = new Size(117, 20);
            label1.TabIndex = 0;
            label1.Text = "Período Inicial";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 84);
            label2.Name = "label2";
            label2.Size = new Size(109, 20);
            label2.TabIndex = 1;
            label2.Text = "Período Final";
            // 
            // dtpInicio
            // 
            dtpInicio.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpInicio.Location = new Point(157, 40);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(235, 27);
            dtpInicio.TabIndex = 4;
            // 
            // dtpFim
            // 
            dtpFim.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFim.Location = new Point(157, 84);
            dtpFim.Name = "dtpFim";
            dtpFim.Size = new Size(235, 27);
            dtpFim.TabIndex = 5;
            // 
            // btnGerar
            // 
            btnGerar.BackColor = Color.Fuchsia;
            btnGerar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGerar.Location = new Point(517, 63);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(116, 28);
            btnGerar.TabIndex = 6;
            btnGerar.Text = "Gerar Relatório";
            btnGerar.UseVisualStyleBackColor = false;
            btnGerar.Click += btnGerar_Click;
            // 
            // dgvRelatorio
            // 
            dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorio.Location = new Point(22, 177);
            dgvRelatorio.Name = "dgvRelatorio";
            dgvRelatorio.Size = new Size(743, 261);
            dgvRelatorio.TabIndex = 7;
            // 
            // lblPercentagem
            // 
            lblPercentagem.AutoSize = true;
            lblPercentagem.BackColor = SystemColors.ControlLightLight;
            lblPercentagem.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPercentagem.ForeColor = Color.Black;
            lblPercentagem.Location = new Point(226, 126);
            lblPercentagem.Name = "lblPercentagem";
            lblPercentagem.Size = new Size(110, 20);
            lblPercentagem.TabIndex = 8;
            lblPercentagem.Text = "Ocupação: 0%";
            // 
            // FrmRelatorioOcupacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(789, 450);
            Controls.Add(lblPercentagem);
            Controls.Add(dgvRelatorio);
            Controls.Add(btnGerar);
            Controls.Add(dtpFim);
            Controls.Add(dtpInicio);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmRelatorioOcupacao";
            Text = "FrmRelatorioOcupacao";
            Load += FrmRelatorioOcupacao_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFim;
        private Button btnGerar;
        private DataGridView dgvRelatorio;
        private Label lblPercentagem;
    }
}