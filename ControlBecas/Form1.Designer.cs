namespace ControlBecas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grbRegistroBecas = new GroupBox();
            btnRegistrar = new Button();
            cmbTipo = new ComboBox();
            txtExtra = new TextBox();
            txtMonto = new TextBox();
            txtIndice = new TextBox();
            lblTipoBeca = new Label();
            lblExtra = new Label();
            lblMonto = new Label();
            lblIndice = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtMatricula = new TextBox();
            lblMatricula = new Label();
            grbAccionesyprocesamiento = new GroupBox();
            lblUltimoAviso = new Label();
            label1 = new Label();
            barraProgreso = new ProgressBar();
            btnReporte = new Button();
            btnNominaAsync = new Button();
            btnPagarIndividual = new Button();
            btnBuscar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            gbrLista = new GroupBox();
            lblPagoBecario = new Label();
            lbllista = new Label();
            dgvBecarios = new DataGridView();
            txtSalida = new TextBox();
            grbRegistroBecas.SuspendLayout();
            grbAccionesyprocesamiento.SuspendLayout();
            gbrLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBecarios).BeginInit();
            SuspendLayout();
            // 
            // grbRegistroBecas
            // 
            grbRegistroBecas.Controls.Add(btnRegistrar);
            grbRegistroBecas.Controls.Add(cmbTipo);
            grbRegistroBecas.Controls.Add(txtExtra);
            grbRegistroBecas.Controls.Add(txtMonto);
            grbRegistroBecas.Controls.Add(txtIndice);
            grbRegistroBecas.Controls.Add(lblTipoBeca);
            grbRegistroBecas.Controls.Add(lblExtra);
            grbRegistroBecas.Controls.Add(lblMonto);
            grbRegistroBecas.Controls.Add(lblIndice);
            grbRegistroBecas.Controls.Add(txtNombre);
            grbRegistroBecas.Controls.Add(lblNombre);
            grbRegistroBecas.Controls.Add(txtMatricula);
            grbRegistroBecas.Controls.Add(lblMatricula);
            grbRegistroBecas.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grbRegistroBecas.ForeColor = SystemColors.ActiveCaptionText;
            grbRegistroBecas.Location = new Point(14, 34);
            grbRegistroBecas.Name = "grbRegistroBecas";
            grbRegistroBecas.Size = new Size(839, 468);
            grbRegistroBecas.TabIndex = 0;
            grbRegistroBecas.TabStop = false;
            grbRegistroBecas.Text = "REGISTRO DE BECARIOS";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.HotTrack;
            btnRegistrar.ForeColor = SystemColors.ControlLightLight;
            btnRegistrar.Location = new Point(150, 404);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(406, 46);
            btnRegistrar.TabIndex = 19;
            btnRegistrar.Text = "Registrar Becario";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Grado", "Posgrado" });
            cmbTipo.Location = new Point(6, 326);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(236, 37);
            cmbTipo.TabIndex = 18;
            // 
            // txtExtra
            // 
            txtExtra.Location = new Point(448, 316);
            txtExtra.Name = "txtExtra";
            txtExtra.Size = new Size(324, 37);
            txtExtra.TabIndex = 17;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(448, 213);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(127, 37);
            txtMonto.TabIndex = 13;
            // 
            // txtIndice
            // 
            txtIndice.Location = new Point(6, 202);
            txtIndice.Name = "txtIndice";
            txtIndice.Size = new Size(162, 37);
            txtIndice.TabIndex = 11;
            // 
            // lblTipoBeca
            // 
            lblTipoBeca.AutoSize = true;
            lblTipoBeca.Location = new Point(6, 284);
            lblTipoBeca.Name = "lblTipoBeca";
            lblTipoBeca.Size = new Size(166, 29);
            lblTipoBeca.TabIndex = 10;
            lblTipoBeca.Text = "Tipo de Beca";
            // 
            // lblExtra
            // 
            lblExtra.AutoSize = true;
            lblExtra.Location = new Point(448, 284);
            lblExtra.Name = "lblExtra";
            lblExtra.Size = new Size(276, 29);
            lblExtra.TabIndex = 8;
            lblExtra.Text = "Carrera / Titulo Previo";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(448, 170);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(87, 29);
            lblMonto.TabIndex = 6;
            lblMonto.Text = "Monto";
            // 
            // lblIndice
            // 
            lblIndice.AutoSize = true;
            lblIndice.Location = new Point(6, 170);
            lblIndice.Name = "lblIndice";
            lblIndice.Size = new Size(358, 29);
            lblIndice.TabIndex = 4;
            lblIndice.Text = "Indice Academico (0.0 - 4.0)";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(448, 96);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(307, 37);
            txtNombre.TabIndex = 3;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(448, 64);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(108, 29);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(6, 88);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(217, 37);
            txtMatricula.TabIndex = 1;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(6, 56);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(120, 29);
            lblMatricula.TabIndex = 0;
            lblMatricula.Text = "Matricula";
            // 
            // grbAccionesyprocesamiento
            // 
            grbAccionesyprocesamiento.Controls.Add(lblUltimoAviso);
            grbAccionesyprocesamiento.Controls.Add(label1);
            grbAccionesyprocesamiento.Controls.Add(barraProgreso);
            grbAccionesyprocesamiento.Controls.Add(btnReporte);
            grbAccionesyprocesamiento.Controls.Add(btnNominaAsync);
            grbAccionesyprocesamiento.Controls.Add(btnPagarIndividual);
            grbAccionesyprocesamiento.Controls.Add(btnBuscar);
            grbAccionesyprocesamiento.Controls.Add(lblBuscar);
            grbAccionesyprocesamiento.Controls.Add(txtBuscar);
            grbAccionesyprocesamiento.Location = new Point(909, 34);
            grbAccionesyprocesamiento.Name = "grbAccionesyprocesamiento";
            grbAccionesyprocesamiento.Size = new Size(891, 468);
            grbAccionesyprocesamiento.TabIndex = 1;
            grbAccionesyprocesamiento.TabStop = false;
            grbAccionesyprocesamiento.Text = "ACCIONES Y PROCESAMIENTO";
            // 
            // lblUltimoAviso
            // 
            lblUltimoAviso.AutoSize = true;
            lblUltimoAviso.Location = new Point(186, 406);
            lblUltimoAviso.Name = "lblUltimoAviso";
            lblUltimoAviso.Size = new Size(83, 29);
            lblUltimoAviso.TabIndex = 10;
            lblUltimoAviso.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(223, 274);
            label1.Name = "label1";
            label1.Size = new Size(443, 29);
            label1.TabIndex = 9;
            label1.Text = "Progreso del Desenbolso / Nomina  ";
            // 
            // barraProgreso
            // 
            barraProgreso.Location = new Point(44, 326);
            barraProgreso.Name = "barraProgreso";
            barraProgreso.Size = new Size(804, 46);
            barraProgreso.TabIndex = 8;
            // 
            // btnReporte
            // 
            btnReporte.BackColor = SystemColors.ControlDark;
            btnReporte.Location = new Point(659, 193);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(232, 46);
            btnReporte.TabIndex = 7;
            btnReporte.Text = "Generar Reporte (es-DO)";
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnNominaAsync
            // 
            btnNominaAsync.BackColor = SystemColors.GradientInactiveCaption;
            btnNominaAsync.Location = new Point(398, 192);
            btnNominaAsync.Name = "btnNominaAsync";
            btnNominaAsync.Size = new Size(244, 46);
            btnNominaAsync.TabIndex = 5;
            btnNominaAsync.Text = "Procesar Nómina Mensual";
            btnNominaAsync.UseVisualStyleBackColor = false;
            btnNominaAsync.Click += btnNominaAsync_Click;
            // 
            // btnPagarIndividual
            // 
            btnPagarIndividual.BackColor = SystemColors.Highlight;
            btnPagarIndividual.Font = new Font("Verdana", 7.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPagarIndividual.ForeColor = SystemColors.ControlLightLight;
            btnPagarIndividual.Location = new Point(24, 193);
            btnPagarIndividual.Name = "btnPagarIndividual";
            btnPagarIndividual.Size = new Size(353, 46);
            btnPagarIndividual.TabIndex = 3;
            btnPagarIndividual.Text = "Desembolsar al Seleccionado";
            btnPagarIndividual.UseVisualStyleBackColor = false;
            btnPagarIndividual.Click += btnPagarIndividual_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.HotTrack;
            btnBuscar.ForeColor = SystemColors.ButtonFace;
            btnBuscar.Location = new Point(448, 88);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(106, 45);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(28, 65);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(226, 29);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Nombre/Matrícula";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(24, 96);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(400, 37);
            txtBuscar.TabIndex = 0;
            // 
            // gbrLista
            // 
            gbrLista.Controls.Add(lblPagoBecario);
            gbrLista.Controls.Add(lbllista);
            gbrLista.Controls.Add(dgvBecarios);
            gbrLista.Location = new Point(20, 543);
            gbrLista.Name = "gbrLista";
            gbrLista.Size = new Size(833, 441);
            gbrLista.TabIndex = 2;
            gbrLista.TabStop = false;
            gbrLista.Text = "Lista de Becarios";
            // 
            // lblPagoBecario
            // 
            lblPagoBecario.AutoSize = true;
            lblPagoBecario.Location = new Point(173, 372);
            lblPagoBecario.Name = "lblPagoBecario";
            lblPagoBecario.Size = new Size(377, 29);
            lblPagoBecario.TabIndex = 2;
            lblPagoBecario.Text = "Total Desembolsado: RD$0.00";
            
            // 
            // lbllista
            // 
            lbllista.AutoSize = true;
            lbllista.Location = new Point(6, 49);
            lbllista.Name = "lbllista";
            lbllista.Size = new Size(262, 29);
            lbllista.TabIndex = 0;
            lbllista.Text = "Becarios Registrados";
            // 
            // dgvBecarios
            // 
            dgvBecarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBecarios.Location = new Point(17, 81);
            dgvBecarios.Name = "dgvBecarios";
            dgvBecarios.ReadOnly = true;
            dgvBecarios.RowHeadersWidth = 82;
            dgvBecarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBecarios.Size = new Size(749, 255);
            dgvBecarios.TabIndex = 1;
            // 
            // txtSalida
            // 
            txtSalida.Location = new Point(937, 574);
            txtSalida.Multiline = true;
            txtSalida.Name = "txtSalida";
            txtSalida.Size = new Size(750, 305);
            txtSalida.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2046, 1054);
            Controls.Add(txtSalida);
            Controls.Add(gbrLista);
            Controls.Add(grbAccionesyprocesamiento);
            Controls.Add(grbRegistroBecas);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Form1";
            grbRegistroBecas.ResumeLayout(false);
            grbRegistroBecas.PerformLayout();
            grbAccionesyprocesamiento.ResumeLayout(false);
            grbAccionesyprocesamiento.PerformLayout();
            gbrLista.ResumeLayout(false);
            gbrLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBecarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grbRegistroBecas;
        private Label lblMatricula;
        private Label lblNombre;
        private TextBox txtMatricula;
        private TextBox txtExtra;
        private TextBox txtMonto;
        private TextBox txtIndice;
        private Label lblTipoBeca;
        private Label lblExtra;
        private Label lblMonto;
        private Label lblIndice;
        private TextBox txtNombre;
        private ComboBox cmbTipo;
        private Button btnRegistrar;
        private GroupBox grbAccionesyprocesamiento;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnReporte;
        private Button btnNominaAsync;
        private Button btnPagarIndividual;
        private ProgressBar barraProgreso;
        private Label label1;
        private GroupBox gbrLista;
        private Label lbllista;
        private TextBox txtSalida;
        private DataGridView dgvBecarios;
        private Label lblUltimoAviso;
        private Label lblPagoBecario;
    }
}
