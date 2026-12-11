using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlBecas.Utilidades;

namespace ControlBecas.Modelos
{
    public abstract class Becario : IEvaluable, IComparable<Becario>
    {
        private double _indiceAcademico;

        [ColumnaReporte("Matrícula")]
        public string Matricula { get; set; }

        [ColumnaReporte("Nombre")]
        public string Nombre { get; set; }

        [ColumnaReporte("Estado")]
        public EstadoBeca Estado { get; set; }

        [ColumnaReporte("Monto Mensual")]               
        public decimal MontoMensual { get; set; }

        [ColumnaReporte("Índice Académico")]
        public double IndiceAcademico
        {
            get => _indiceAcademico;
            set
            {
                if (value < 0.0 || value > 4.0)
                    throw new ArgumentOutOfRangeException(nameof(IndiceAcademico), "El índice debe estar entre 0.0 y 4.0.");
                _indiceAcademico = value;
            }
        }

        protected Becario(string matricula, string nombre, double indice, decimal montoMensual)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new ArgumentException("La matrícula es obligatoria.");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");

            IndiceAcademico = indice; // Usa la validación de arriba
            MontoMensual = montoMensual;
            Estado = EstadoBeca.Activa;
            Matricula = matricula;
            Nombre = nombre;
        }

        public abstract string ObtenerTipoBeca();

        public virtual bool CumpleRequisitos()
        {
            return Estado == EstadoBeca.Activa && IndiceAcademico >= 3.0;
        }

        public int CompareTo(Becario? otro)
        {
            if (otro == null) return 1;
            return otro.IndiceAcademico.CompareTo(this.IndiceAcademico); // Ordena de mayor a menor índice
        }
    }
}