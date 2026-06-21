namespace SGH_Hotel.Forms
{
    partial class FrmReservas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmReservas));
            cmbCliente = new ComboBox();
            cmbEstado = new ComboBox();
            cmbQuarto = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtpEntrada = new DateTimePicker();
            dtpSaida = new DateTimePicker();
            btnReservar = new Button();
            btnCancelarReserva = new Button();
            btnLimpar = new Button();
            dgvReservas = new DataGridView();
            btnEditar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(90, 41);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(208, 28);
            cmbCliente.TabIndex = 0;
            // 
            // cmbEstado
            // 
            cmbEstado.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(90, 126);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(208, 28);
            cmbEstado.TabIndex = 1;
            // 
            // cmbQuarto
            // 
            cmbQuarto.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbQuarto.FormattingEnabled = true;
            cmbQuarto.Location = new Point(90, 82);
            cmbQuarto.Name = "cmbQuarto";
            cmbQuarto.Size = new Size(208, 28);
            cmbQuarto.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 49);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 3;
            label1.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.MenuHighlight;
            label2.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 90);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 4;
            label2.Text = "Quarto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.MenuHighlight;
            label3.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 134);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 5;
            label3.Text = "Estado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.MenuHighlight;
            label4.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 179);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 6;
            label4.Text = "Entrada";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.MenuHighlight;
            label5.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 224);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 7;
            label5.Text = "Saida";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpEntrada.Location = new Point(98, 172);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(200, 27);
            dtpEntrada.TabIndex = 8;
            // 
            // dtpSaida
            // 
            dtpSaida.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpSaida.Location = new Point(90, 217);
            dtpSaida.Name = "dtpSaida";
            dtpSaida.Size = new Size(208, 27);
            dtpSaida.TabIndex = 9;
            dtpSaida.ValueChanged += dtpSaida_ValueChanged;
            // 
            // btnReservar
            // 
            btnReservar.BackColor = Color.Fuchsia;
            btnReservar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReservar.Location = new Point(8, 291);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(84, 36);
            btnReservar.TabIndex = 10;
            btnReservar.Text = "Reservar";
            btnReservar.UseVisualStyleBackColor = false;
            btnReservar.Click += btnReservar_Click;
            // 
            // btnCancelarReserva
            // 
            btnCancelarReserva.BackColor = Color.OrangeRed;
            btnCancelarReserva.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelarReserva.Location = new Point(80, 350);
            btnCancelarReserva.Name = "btnCancelarReserva";
            btnCancelarReserva.Size = new Size(151, 36);
            btnCancelarReserva.TabIndex = 11;
            btnCancelarReserva.Text = "CancelarReserva";
            btnCancelarReserva.UseVisualStyleBackColor = false;
            btnCancelarReserva.Click += btnCancelarReserva_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.Salmon;
            btnLimpar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(214, 291);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(84, 36);
            btnLimpar.TabIndex = 12;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // dgvReservas
            // 
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(304, 41);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.Size = new Size(535, 381);
            dgvReservas.TabIndex = 13;
            dgvReservas.CellContentClick += dgvReservasGridView1_CellContentClick;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.Olive;
            btnEditar.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(114, 291);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(84, 36);
            btnEditar.TabIndex = 14;
            btnEditar.Text = "Editar\n";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // FrmReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(851, 440);
            Controls.Add(btnEditar);
            Controls.Add(dgvReservas);
            Controls.Add(btnLimpar);
            Controls.Add(btnCancelarReserva);
            Controls.Add(btnReservar);
            Controls.Add(dtpSaida);
            Controls.Add(dtpEntrada);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbQuarto);
            Controls.Add(cmbEstado);
            Controls.Add(cmbCliente);
            Name = "FrmReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmReservas";
            Load += FrmReservas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCliente;
        private ComboBox cmbEstado;
        private ComboBox cmbQuarto;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpEntrada;
        private DateTimePicker dtpSaida;
        private Button btnReservar;
        private Button btnCancelarReserva;
        private Button btnLimpar;
        private DataGridView dgvReservas;
        private Button btnEditar;
    }
}