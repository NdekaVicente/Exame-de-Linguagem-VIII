namespace SGH_Hotel.Forms
{
    partial class FrmQuartos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmQuartos));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNumero = new TextBox();
            txtComodidades = new TextBox();
            txtPrecoNoite = new TextBox();
            txtCapacidade = new TextBox();
            txtAndar = new TextBox();
            cmbTipo = new ComboBox();
            chkDisponivel = new CheckBox();
            btnGuardar = new Button();
            btnLimpar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            dgvQuartos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvQuartos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 24);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "Número";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 232);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 1;
            label2.Text = "Andar";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.MenuHighlight;
            label3.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(22, 187);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 2;
            label3.Text = "Comodidades";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.MenuHighlight;
            label4.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(22, 143);
            label4.Name = "label4";
            label4.Size = new Size(122, 20);
            label4.TabIndex = 3;
            label4.Text = "Preço por Noite";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.MenuHighlight;
            label5.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(22, 106);
            label5.Name = "label5";
            label5.Size = new Size(95, 20);
            label5.TabIndex = 4;
            label5.Text = "Capacidade";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.MenuHighlight;
            label6.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(22, 61);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 5;
            label6.Text = "Tipo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.MenuHighlight;
            label7.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(22, 277);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 6;
            label7.Text = "Disponível";
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumero.Location = new Point(122, 17);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(204, 27);
            txtNumero.TabIndex = 7;
            // 
            // txtComodidades
            // 
            txtComodidades.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtComodidades.Location = new Point(148, 184);
            txtComodidades.Name = "txtComodidades";
            txtComodidades.Size = new Size(178, 27);
            txtComodidades.TabIndex = 8;
            // 
            // txtPrecoNoite
            // 
            txtPrecoNoite.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecoNoite.Location = new Point(159, 140);
            txtPrecoNoite.Name = "txtPrecoNoite";
            txtPrecoNoite.Size = new Size(167, 27);
            txtPrecoNoite.TabIndex = 9;
            // 
            // txtCapacidade
            // 
            txtCapacidade.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCapacidade.Location = new Point(138, 99);
            txtCapacidade.Name = "txtCapacidade";
            txtCapacidade.Size = new Size(188, 27);
            txtCapacidade.TabIndex = 10;
            // 
            // txtAndar
            // 
            txtAndar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAndar.Location = new Point(101, 229);
            txtAndar.Name = "txtAndar";
            txtAndar.Size = new Size(225, 27);
            txtAndar.TabIndex = 11;
            // 
            // cmbTipo
            // 
            cmbTipo.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(84, 58);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(242, 28);
            cmbTipo.TabIndex = 12;
            // 
            // chkDisponivel
            // 
            chkDisponivel.AutoSize = true;
            chkDisponivel.BackColor = Color.DarkGray;
            chkDisponivel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkDisponivel.Location = new Point(178, 277);
            chkDisponivel.Name = "chkDisponivel";
            chkDisponivel.Size = new Size(106, 24);
            chkDisponivel.TabIndex = 13;
            chkDisponivel.Text = "Disponivel";
            chkDisponivel.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Fuchsia;
            btnGuardar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(122, 335);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 35);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.Olive;
            btnLimpar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(234, 403);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(92, 35);
            btnLimpar.TabIndex = 15;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Salmon;
            btnEliminar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(122, 403);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 35);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.LawnGreen;
            btnEditar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(12, 403);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(92, 35);
            btnEditar.TabIndex = 17;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // dgvQuartos
            // 
            dgvQuartos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvQuartos.Location = new Point(332, 21);
            dgvQuartos.Name = "dgvQuartos";
            dgvQuartos.Size = new Size(774, 417);
            dgvQuartos.TabIndex = 18;
            dgvQuartos.CellContentClick += dgvQuartos_CellContentClick;
            // 
            // FrmQuartos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1118, 450);
            Controls.Add(dgvQuartos);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpar);
            Controls.Add(btnGuardar);
            Controls.Add(chkDisponivel);
            Controls.Add(cmbTipo);
            Controls.Add(txtAndar);
            Controls.Add(txtCapacidade);
            Controls.Add(txtPrecoNoite);
            Controls.Add(txtComodidades);
            Controls.Add(txtNumero);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmQuartos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmQuartos";
            Load += FrmQuartos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvQuartos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNumero;
        private TextBox txtComodidades;
        private TextBox txtPrecoNoite;
        private TextBox txtCapacidade;
        private TextBox txtAndar;
        private ComboBox cmbTipo;
        private CheckBox chkDisponivel;
        private Button btnGuardar;
        private Button btnLimpar;
        private Button btnEliminar;
        private Button btnEditar;
        private DataGridView dgvQuartos;
    }
}