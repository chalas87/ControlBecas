using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlBecas.Modelos
{
    public class BecaException : Exception
    {
        public string MatriculaAfectada { get; }

        public BecaException(string mensaje, string matricula) : base(mensaje)
        {
            MatriculaAfectada = matricula;
        }
    }
}