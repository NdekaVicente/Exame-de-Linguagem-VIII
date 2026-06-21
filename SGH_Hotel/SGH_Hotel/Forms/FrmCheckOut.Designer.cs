namespace SGH_Hotel.Forms
{
    partial class FrmCheckOut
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckOut));
            cmbEstadia = new ComboBox();
            label1 = new Label();
            btnCheckOut = new Button();
            label2 = new Label();
            txtFactura = new TextBox();
            btnPDF = new Button();
            SuspendLayout();
            // 
            // cmbEstadia
            // 
            cmbEstadia.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstadia.FormattingEnabled = true;
            cmbEstadia.Location = new Point(99, 45);
            cmbEstadia.Name = "cmbEstadia";
            cmbEstadia.Size = new Size(256, 28);
            cmbEstadia.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 44);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 2;
            label1.Text = "Estadia";
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.Fuchsia;
            btnCheckOut.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckOut.Location = new Point(240, 388);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(165, 40);
            btnCheckOut.TabIndex = 3;
            btnCheckOut.Text = "Realizar Check-Out";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 106);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 4;
            label2.Text = "Factura";
            // 
            // txtFactura
            // 
            txtFactura.BackColor = SystemColors.ControlDark;
            txtFactura.Location = new Point(99, 107);
            txtFactura.Multiline = true;
            txtFactura.Name = "txtFactura";
            txtFactura.ReadOnly = true;
            txtFactura.ScrollBars = ScrollBars.Vertical;
            txtFactura.Size = new Size(462, 212);
            txtFactura.TabIndex = 5;
            // 
            // btnPDF
            // 
            btnPDF.BackColor = Color.Fuchsia;
            btnPDF.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPDF.Location = new Point(649, 176);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(165, 40);
            btnPDF.TabIndex = 6;
            btnPDF.Text = "Gerar PDF";
            btnPDF.UseVisualStyleBackColor = false;
            btnPDF.Click += btnPDF_Click;
            // 
            // FrmCheckOut
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(876, 473);
            Controls.Add(btnPDF);
            Controls.Add(txtFactura);
            Controls.Add(label2);
            Controls.Add(btnCheckOut);
            Controls.Add(label1);
            Controls.Add(cmbEstadia);
            Name = "FrmCheckOut";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCheckOut";
            Load += FrmCheckOut_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbEstadia;
        private Label label1;
        private Button btnCheckOut;
        private Label label2;
        private TextBox txtFactura;
        private Button btnPDF;
    }
}