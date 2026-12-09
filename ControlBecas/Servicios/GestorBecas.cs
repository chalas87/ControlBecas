using ControlBecas.Modelos;

namespace ControlBecas.Servicios
{
    public class GestorBecas
    {
        // Almacenamiento en memoria usando nuestro genérico y un Dictionary
        private readonly Repositorio<Becario> _becarios = new Repositorio<Becario>();
        private readonly Repositorio<Desembolso> _desembolsos = new Repositorio<Desembolso>();
        private readonly Dictionary<string, Becario> _indicePorMatricula = new Dictionary<string, Becario>(StringComparer.OrdinalIgnoreCase);

        // Evento propio para avisar cuando se realiza un pago
        public event EventHandler<Desembolso>? DesembolsoRealizado;

        public void RegistrarBecario(Becario becario)
        {
            if (_indicePorMatricula.ContainsKey(becario.Matricula))
                throw new BecaException($"Ya existe un becario con la matrícula {becario.Matricula}.", becario.Matricula);

            _becarios.Agregar(becario);
            _indicePorMatricula[becario.Matricula] = becario;
        }

        public decimal CalcularMontoTotal(Becario becario)
        {
            // Expresión switch con patrones (Pattern Matching)
            decimal bonoExcelencia = becario switch
            {
                BecarioPosgrado when becario.IndiceAcademico >= 3.8 => 3000m,
                BecarioGrado when becario.IndiceAcademico >= 3.8 => 1500m,
                _ => 0m
            };

            return becario.MontoMensual + bonoExcelencia;
        }

        public Desembolso EjecutarDesembolso(string matricula, string concepto)
        {
            if (!_indicePorMatricula.TryGetValue(matricula, out Becario? becario))
                throw new BecaException("Matrícula no encontrada en el sistema.", matricula);

            if (!becario.CumpleRequisitos())
                throw new BecaException($"El becario {becario.Nombre} no cumple los requisitos (Estado: {becario.Estado}, Índice: {becario.IndiceAcademico}).", matricula);

            decimal totalAPagar = CalcularMontoTotal(becario);
            var recibo = new Desembolso(becario.Matricula, totalAPagar, DateTime.Now, concepto);

            _desembolsos.Agregar(recibo);

            // Disparamos el evento propio para que los suscriptores se enteren
            DesembolsoRealizado?.Invoke(this, recibo);

            return recibo;
        }

        public List<Becario> ObtenerBecariosOrdenados()
        {
            var lista = _becarios.ObtenerTodos();
            lista.Sort(); // Usa el IComparable que programamos en Becario
            return lista;
        }

        public List<Desembolso> ObtenerHistorialDesembolsos()
        {
            return _desembolsos.ObtenerTodos();
        }
        public List<Becario> BuscarBecarios(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
                return ObtenerBecariosOrdenados();

            // Uso de lambda (b => ...) y búsqueda sin importar mayúsculas/minúsculas
            return _becarios
                .Where(b => b.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                            b.Matricula.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(b => b.IndiceAcademico)
                .ToList();
        }

        public async Task<int> ProcesarNominaMensualAsync(string concepto, IProgress<int>? progreso = null)
        {
            var lista = _becarios.ObtenerTodos();
            int procesados = 0;

            for (int i = 0; i < lista.Count; i++)
            {
                var becario = lista[i];

                // Simulamos una validación bancaria/académica de medio segundo para que se aprecie el async sin congelar la UI
                await Task.Delay(500);

                if (becario.CumpleRequisitos())
                {
                    EjecutarDesembolso(becario.Matricula, concepto);
                    procesados++;
                }

                // Calculamos el porcentaje (0 a 100) y avisamos a la barra de progreso
                int porcentaje = (int)(((i + 1) / (double)lista.Count) * 100);
                progreso?.Report(porcentaje);
            }

            return procesados;
        }
    }
}