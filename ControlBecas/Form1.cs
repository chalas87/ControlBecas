using ControlBecas.Modelos;
using ControlBecas.Servicios;
using ControlBecas.Utilidades;

namespace ControlBecas
{
    public partial class Form1 : Form
    {
        private readonly GestorBecas _gestor = new GestorBecas();
        private decimal _totalDesembolsadoAcumulado = 0;

        public Form1()
        {
            InitializeComponent();

            // Aseguramos que el ComboBox arranque seleccionado en "Grado"
            if (cmbTipo.Items.Count > 0)
                cmbTipo.SelectedIndex = 0;

            // Suscriptor 1 del evento propio: actualiza el total en tu etiqueta pagoBecario
            _gestor.DesembolsoRealizado += (sender, desembolso) =>
            {
                _totalDesembolsadoAcumulado += desembolso.Monto;
                lblPagoBecario.Text = $"Total Desembolsado: {_totalDesembolsadoAcumulado.APesosDominicanos()}";
            };

            // Suscriptor 2 del evento propio: escribe el recibo en txtSalida y actualiza estado
            _gestor.DesembolsoRealizado += (sender, desembolso) =>
            {
                txtSalida.AppendText($"[PAGO] Se desembolsó {desembolso.Monto.APesosDominicanos()} a {desembolso.MatriculaBecario} ({desembolso.Concepto}).{Environment.NewLine}");
                lblUltimoAviso.Text = $"Último aviso: Desembolso aprobado para {desembolso.MatriculaBecario}";
            };

            CargarDatosTabla();
        }

        private void CargarDatosTabla(List<Becario>? listaFiltrada = null)
        {
            var datos = listaFiltrada ?? _gestor.ObtenerBecariosOrdenados();
            dgvBecarios.DataSource = null;
            dgvBecarios.DataSource = datos;
        }

        // 1. Registrar Becario (con try/catch específicos para evitar cierres inesperados)
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                string matricula = txtMatricula.Text.Trim();
                string nombre = txtNombre.Text.Trim();
                string extra = txtExtra.Text.Trim();

                if (!double.TryParse(txtIndice.Text, out double indice))
                    throw new FormatException("El índice académico debe ser un número válido (ej. 3.85).");

                if (!decimal.TryParse(txtMonto.Text, out decimal monto))
                    throw new FormatException("El monto mensual debe ser un número válido (ej. 15000).");

                string tipo = cmbTipo.SelectedItem?.ToString() ?? "Grado";

                Becario nuevoBecario = tipo == "Grado"
                    ? new BecarioGrado(matricula, nombre, indice, monto, extra, 1)
                    : new BecarioPosgrado(matricula, nombre, indice, monto, extra);

                _gestor.RegistrarBecario(nuevoBecario);
                CargarDatosTabla();

                txtMatricula.Clear();
                txtNombre.Clear();
                txtIndice.Clear();
                txtMonto.Clear();
                txtExtra.Clear();

                MessageBox.Show("Becario registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BecaException ex)
            {
                MessageBox.Show(ex.Message, "Regla de Beca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Datos Inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Buscar Becario
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string criterio = txtBuscar.Text.Trim();
            var resultados = _gestor.BuscarBecarios(criterio);
            CargarDatosTabla(resultados);
        }

        // 3. Desembolsar al Becario Seleccionado en la tabla
        private void btnPagarIndividual_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBecarios.CurrentRow?.DataBoundItem is not Becario seleccionado)
                {
                    MessageBox.Show("Seleccione un becario de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _gestor.EjecutarDesembolso(seleccionado.Matricula, "Pago Mensual Individual");
                MessageBox.Show($"Desembolso aprobado para {seleccionado.Nombre}.", "Pago Realizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BecaException ex)
            {
                MessageBox.Show(ex.Message, "No elegible para pago", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. Procesar Nómina Mensual Asíncrona con barra de progreso
        private async void btnNominaAsync_Click(object sender, EventArgs e)
        {
            btnNominaAsync.Enabled = false;
            barraProgreso.Value = 0;
            lblUltimoAviso.Text = "Procesando nómina mensual...";

            var progreso = new Progress<int>(porcentaje =>
            {
                barraProgreso.Value = porcentaje;
            });

            int pagados = await _gestor.ProcesarNominaMensualAsync("Nómina Mensual General", progreso);

            lblUltimoAviso.Text = $"Nómina completada: {pagados} becarios pagados.";
            btnNominaAsync.Enabled = true;

            MessageBox.Show($"Proceso finalizado. Se realizaron {pagados} desembolsos.", "Nómina Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 5. Generar Reporte Oficial con Reflection y StringBuilder (es-DO)
        private void btnReporte_Click(object sender, EventArgs e)
        {
            var becarios = _gestor.ObtenerBecariosOrdenados();
            txtSalida.Text = GeneradorReportes.GenerarReporteBecarios(becarios);
        }
    }
}