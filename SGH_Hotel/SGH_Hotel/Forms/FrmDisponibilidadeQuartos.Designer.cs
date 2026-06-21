namespace SGH_Hotel.Forms
{
    partial class FrmDisponibilidadeQuartos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDisponibilidadeQuartos));
            dgvQuartos = new DataGridView();
            lblTotal = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvQuartos).BeginInit();
            SuspendLayout();
            // 
            // dgvQuartos
            // 
            dgvQuartos.BackgroundColor = SystemColors.ControlDarkDark;
            dgvQuartos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvQuartos.Location = new Point(12, 80);
            dgvQuartos.Name = "dgvQuartos";
            dgvQuartos.Size = new Size(803, 335);
            dgvQuartos.TabIndex = 0;
            dgvQuartos.CellContentClick += dgvQuartos_CellContentClick;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.White;
            lblTotal.Font = new Font("Century", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(552, 45);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(30, 25);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "...";
            lblTotal.Click += lblTotal_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.HighlightText;
            label1.Font = new Font("Century", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(245, 45);
            label1.Name = "label1";
            label1.Size = new Size(301, 25);
            label1.TabIndex = 2;
            label1.Text = "Total de Quartos disponíveis:";
            // 
            // FrmDisponibilidadeQuartos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(827, 450);
            Controls.Add(label1);
            Controls.Add(lblTotal);
            Controls.Add(dgvQuartos);
            Name = "FrmDisponibilidadeQuartos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmDisponibilidadeQuartos";
            Load += FrmDisponibilidadeQuartos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvQuartos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvQuartos;
        private Label lblTotal;
        private Label label1;
    }
}