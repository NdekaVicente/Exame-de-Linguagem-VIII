namespace SGH_Hotel.Forms
{
    partial class FrmServicos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServicos));
            label1 = new Label();
            cmbEstadia = new ComboBox();
            cmbServico = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            txtPreco = new TextBox();
            btnAdicionar = new Button();
            dgvServicos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 52);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 0;
            label1.Text = "Estadia";
            // 
            // cmbEstadia
            // 
            cmbEstadia.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstadia.FormattingEnabled = true;
            cmbEstadia.Location = new Point(93, 49);
            cmbEstadia.Name = "cmbEstadia";
            cmbEstadia.Size = new Size(201, 28);
            cmbEstadia.TabIndex = 1;
            // 
            // cmbServico
            // 
            cmbServico.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbServico.FormattingEnabled = true;
            cmbServico.Location = new Point(93, 91);
            cmbServico.Name = "cmbServico";
            cmbServico.Size = new Size(201, 28);
            cmbServico.TabIndex = 2;
            cmbServico.SelectedIndexChanged += cmbServico_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 99);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 3;
            label2.Text = "Serviço";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.MenuHighlight;
            label3.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 141);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 4;
            label3.Text = "Preço";
            // 
            // txtPreco
            // 
            txtPreco.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPreco.Location = new Point(93, 134);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(201, 27);
            txtPreco.TabIndex = 5;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.Fuchsia;
            btnAdicionar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdicionar.Location = new Point(126, 307);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(93, 35);
            btnAdicionar.TabIndex = 6;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // dgvServicos
            // 
            dgvServicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicos.Location = new Point(317, 30);
            dgvServicos.Name = "dgvServicos";
            dgvServicos.Size = new Size(345, 408);
            dgvServicos.TabIndex = 7;
            dgvServicos.CellContentClick += dgvServicos_CellContentClick;
            // 
            // FrmServicos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(684, 450);
            Controls.Add(dgvServicos);
            Controls.Add(btnAdicionar);
            Controls.Add(txtPreco);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbServico);
            Controls.Add(cmbEstadia);
            Controls.Add(label1);
            Name = "FrmServicos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmServicos";
            Load += FrmServicos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbEstadia;
        private ComboBox cmbServico;
        private Label label2;
        private Label label3;
        private TextBox txtPreco;
        private Button btnAdicionar;
        private DataGridView dgvServicos;
    }
}