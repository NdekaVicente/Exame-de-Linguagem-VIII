namespace SGH_Hotel.Forms
{
    partial class FrmMonitorReservas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMonitorReservas));
            dgvReservas = new DataGridView();
            btnAtualizar = new Button();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // dgvReservas
            // 
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(12, 68);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.Size = new Size(741, 321);
            dgvReservas.TabIndex = 0;
            dgvReservas.CellContentClick += dgvReservas_CellContentClick;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.Fuchsia;
            btnAtualizar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAtualizar.Location = new Point(307, 406);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(93, 32);
            btnAtualizar.TabIndex = 1;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Century", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(380, 25);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(40, 23);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "......";
            // 
            // FrmMonitorReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotal);
            Controls.Add(btnAtualizar);
            Controls.Add(dgvReservas);
            Name = "FrmMonitorReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMonitorReservas";
            Load += FrmMonitorReservas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvReservas;
        private Button btnAtualizar;
        private Label lblTotal;
    }
}