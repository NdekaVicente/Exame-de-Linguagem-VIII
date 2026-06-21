namespace SGH_Hotel.Forms
{
    partial class FrmCheckIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckIn));
            label1 = new Label();
            cmbReserva = new ComboBox();
            btnCheckIn = new Button();
            dgvEstadias = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEstadias).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 137);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "Reserva";
            // 
            // cmbReserva
            // 
            cmbReserva.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbReserva.FormattingEnabled = true;
            cmbReserva.Location = new Point(87, 134);
            cmbReserva.Name = "cmbReserva";
            cmbReserva.Size = new Size(249, 28);
            cmbReserva.TabIndex = 1;
            cmbReserva.SelectedIndexChanged += cmbReserva_SelectedIndexChanged;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.Fuchsia;
            btnCheckIn.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckIn.Location = new Point(139, 287);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(104, 34);
            btnCheckIn.TabIndex = 2;
            btnCheckIn.Text = "CheckIn";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // dgvEstadias
            // 
            dgvEstadias.BackgroundColor = SystemColors.ControlDarkDark;
            dgvEstadias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstadias.Location = new Point(342, 0);
            dgvEstadias.Name = "dgvEstadias";
            dgvEstadias.Size = new Size(447, 449);
            dgvEstadias.TabIndex = 3;
            // 
            // FrmCheckIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(792, 450);
            Controls.Add(dgvEstadias);
            Controls.Add(btnCheckIn);
            Controls.Add(cmbReserva);
            Controls.Add(label1);
            Name = "FrmCheckIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCheckIn";
            Load += FrmCheckIn_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstadias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbReserva;
        private Button btnCheckIn;
        private DataGridView dgvEstadias;
    }
}