using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlBecas.Modelos
{
    public class BecarioGrado : Becario
    {
        public string Carrera { get; set; }
        public int cuatrimestre { get; set; }

        public BecarioGrado(string matricula, string nombre, double
            indice, decimal montoMensual, string carrera,
            int cuatrimnestre) : base(matricula, nombre, indice, montoMensual)

        {
            if (string.IsNullOrWhiteSpace(carrera))
                throw new ArgumentException("La carrera es obligatoria.");

            Carrera = carrera;
            cuatrimestre = cuatrimnestre;
        }
        public override string ObtenerTipoBeca()
        {
            return $"Beca de Grado - {Carrera}";
        }
    }
}
