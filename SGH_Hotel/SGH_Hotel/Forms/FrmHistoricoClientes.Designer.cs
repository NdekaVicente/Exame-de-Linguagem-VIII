namespace SGH_Hotel.Forms
{
    partial class FrmHistoricoClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHistoricoClientes));
            label2 = new Label();
            cmbCliente = new ComboBox();
            btnPesquisar = new Button();
            dgvHistorico = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 54);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 5;
            label2.Text = "Cliente";
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(99, 51);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(181, 28);
            cmbCliente.TabIndex = 6;
            // 
            // btnPesquisar
            // 
            btnPesquisar.BackColor = Color.Fuchsia;
            btnPesquisar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPesquisar.Location = new Point(99, 272);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(101, 40);
            btnPesquisar.TabIndex = 7;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = false;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // dgvHistorico
            // 
            dgvHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorico.Location = new Point(286, 42);
            dgvHistorico.Name = "dgvHistorico";
            dgvHistorico.Size = new Size(624, 386);
            dgvHistorico.TabIndex = 8;
            // 
            // FrmHistoricoClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(922, 450);
            Controls.Add(dgvHistorico);
            Controls.Add(btnPesquisar);
            Controls.Add(cmbCliente);
            Controls.Add(label2);
            Name = "FrmHistoricoClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmHistoricoClientes";
            Load += FrmHistoricoClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private ComboBox cmbCliente;
        private Button btnPesquisar;
        private DataGridView dgvHistorico;
    }
}