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
            lblMatricula = new Label();
            txtMatricula = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblIndice = new Label();
            lblMonto = new Label();
            lblExtra = new Label();
            lblTipoBeca = new Label();
            txtIndice = new TextBox();
            txtMonto = new TextBox();
            textBox4 = new TextBox();
            cmbTipo = new ComboBox();
            btnRegistrar = new Button();
            grbAccionesyprocesamiento = new GroupBox();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            btnBuscar = new Button();
            btnPagarIndividual = new Button();
            btnNominaAsync = new Button();
            btnReporte = new Button();
            barraProgreso = new ProgressBar();
            label1 = new Label();
            grbRegistroBecas.SuspendLayout();
            grbAccionesyprocesamiento.SuspendLayout();
            SuspendLayout();
            // 
            // grbRegistroBecas
            // 
            grbRegistroBecas.Controls.Add(btnRegistrar);
            grbRegistroBecas.Controls.Add(cmbTipo);
            grbRegistroBecas.Controls.Add(textBox4);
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
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(6, 56);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(120, 29);
            lblMatricula.TabIndex = 0;
            lblMatricula.Text = "Matricula";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(6, 88);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(217, 37);
            txtMatricula.TabIndex = 1;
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
            // txtNombre
            // 
            txtNombre.Location = new Point(448, 96);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(307, 37);
            txtNombre.TabIndex = 3;
            // 
            // lblIndice
            // 
            lblIndice.AutoSize = true;
            lblIndice.Location = new Point(6, 170);
            lblIndice.Name = "lblIndice";
            lblIndice.Size = new Size(358, 29);
            lblIndice.TabIndex = 4;
            lblIndice.Text = "Indice Academico (0.0 - 4.0)";
            lblIndice.Click += label1_Click;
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
            // lblExtra
            // 
            lblExtra.AutoSize = true;
            lblExtra.Location = new Point(448, 284);
            lblExtra.Name = "lblExtra";
            lblExtra.Size = new Size(276, 29);
            lblExtra.TabIndex = 8;
            lblExtra.Text = "Carrera / Titulo Previo";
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
            // txtIndice
            // 
            txtIndice.Location = new Point(6, 202);
            txtIndice.Name = "txtIndice";
            txtIndice.Size = new Size(162, 37);
            txtIndice.TabIndex = 11;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(448, 213);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(127, 37);
            txtMonto.TabIndex = 13;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(448, 316);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(324, 37);
            textBox4.TabIndex = 17;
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
            // 
            // grbAccionesyprocesamiento
            // 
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
            // txtBuscar
            // 
            txtBuscar.Location = new Point(24, 96);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(400, 37);
            txtBuscar.TabIndex = 0;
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
            btnReporte.Click += button3_Click;
            // 
            // barraProgreso
            // 
            barraProgreso.Location = new Point(43, 343);
            barraProgreso.Name = "barraProgreso";
            barraProgreso.Size = new Size(804, 46);
            barraProgreso.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(213, 284);
            label1.Name = "label1";
            label1.Size = new Size(443, 29);
            label1.TabIndex = 9;
            label1.Text = "Progreso del Desenbolso / Nomina  ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2046, 921);
            Controls.Add(grbAccionesyprocesamiento);
            Controls.Add(grbRegistroBecas);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Form1";
            grbRegistroBecas.ResumeLayout(false);
            grbRegistroBecas.PerformLayout();
            grbAccionesyprocesamiento.ResumeLayout(false);
            grbAccionesyprocesamiento.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbRegistroBecas;
        private Label lblMatricula;
        private Label lblNombre;
        private TextBox txtMatricula;
        private TextBox textBox4;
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
    }
}
