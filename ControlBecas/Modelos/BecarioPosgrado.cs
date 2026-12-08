using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlBecas.Modelos
{
   public class BecarioPosgrado : Becario
    {
        public string TituloPrevio { get; set; }

        public BecarioPosgrado(string matricula, string nombre, double indice, decimal montoMensual, string tituloPrevio)
            : base(matricula, nombre, indice, montoMensual)
        {
            if (string.IsNullOrWhiteSpace(tituloPrevio))
                throw new ArgumentException("El título previo es obligatorio.");
            TituloPrevio = tituloPrevio;

            TituloPrevio = tituloPrevio;
        }

        public override string ObtenerTipoBeca()
        {
            return $"Beca de Posgrado - {TituloPrevio}";
        }
        
        public override bool CumpleRequisitos()
        {
            // Requisitos específicos para becarios de posgrado
            return base.CumpleRequisitos() && IndiceAcademico >= 3.5;
        }
    }
}

