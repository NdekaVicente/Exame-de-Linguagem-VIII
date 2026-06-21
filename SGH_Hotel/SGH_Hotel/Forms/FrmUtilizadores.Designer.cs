namespace SGH_Hotel.Forms
{
    partial class FrmUtilizadores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUtilizadores));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNome = new TextBox();
            txtUtilizador = new TextBox();
            txtSenha = new TextBox();
            cmbPerfil = new ComboBox();
            btnNovo = new Button();
            button1 = new Button();
            button2 = new Button();
            btnEliminar = new Button();
            dgvUtilizadores = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUtilizadores).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 32);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(27, 82);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 1;
            label2.Text = "Utilizador";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.MenuHighlight;
            label3.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 129);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 2;
            label3.Text = "Palavra-passe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.MenuHighlight;
            label4.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(29, 183);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 3;
            label4.Text = "Perfil";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(102, 29);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(245, 23);
            txtNome.TabIndex = 4;
            // 
            // txtUtilizador
            // 
            txtUtilizador.Location = new Point(120, 79);
            txtUtilizador.Name = "txtUtilizador";
            txtUtilizador.Size = new Size(227, 23);
            txtUtilizador.TabIndex = 5;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(162, 126);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(185, 23);
            txtSenha.TabIndex = 6;
            // 
            // cmbPerfil
            // 
            cmbPerfil.FormattingEnabled = true;
            cmbPerfil.Location = new Point(102, 180);
            cmbPerfil.Name = "cmbPerfil";
            cmbPerfil.Size = new Size(245, 23);
            cmbPerfil.TabIndex = 7;
            // 
            // btnNovo
            // 
            btnNovo.BackColor = Color.Fuchsia;
            btnNovo.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNovo.Location = new Point(138, 263);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(88, 34);
            btnNovo.TabIndex = 8;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LawnGreen;
            button1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 341);
            button1.Name = "button1";
            button1.Size = new Size(88, 34);
            button1.TabIndex = 9;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Olive;
            button2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(259, 341);
            button2.Name = "button2";
            button2.Size = new Size(88, 34);
            button2.TabIndex = 10;
            button2.Text = "Editar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Salmon;
            btnEliminar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(138, 341);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(88, 34);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvUtilizadores
            // 
            dgvUtilizadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUtilizadores.Location = new Point(353, 32);
            dgvUtilizadores.Name = "dgvUtilizadores";
            dgvUtilizadores.Size = new Size(457, 343);
            dgvUtilizadores.TabIndex = 12;
            dgvUtilizadores.CellContentClick += dgvUtilizadores_CellContentClick;
            // 
            // FrmUtilizadores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(822, 415);
            Controls.Add(dgvUtilizadores);
            Controls.Add(btnEliminar);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnNovo);
            Controls.Add(cmbPerfil);
            Controls.Add(txtSenha);
            Controls.Add(txtUtilizador);
            Controls.Add(txtNome);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUtilizadores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUtilizadores";
            Load += FrmUtilizadores_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUtilizadores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNome;
        private TextBox txtUtilizador;
        private TextBox txtSenha;
        private ComboBox cmbPerfil;
        private Button btnNovo;
        private Button button1;
        private Button button2;
        private Button btnEliminar;
        private DataGridView dgvUtilizadores;
    }
}