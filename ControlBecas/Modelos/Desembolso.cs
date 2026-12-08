using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlBecas.Modelos
{
    public record Desembolso(string MatriculaBecario, decimal Monto, DateTime Fecha, string Concepto);
}
