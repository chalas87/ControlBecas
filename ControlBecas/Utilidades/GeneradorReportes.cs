using System.Reflection;
using System.Text;
using ControlBecas.Modelos;

namespace ControlBecas.Utilidades
{
    public static class GeneradorReportes
    {
        public static string GenerarReporteBecarios(IEnumerable<Becario> becarios)
        {
            StringBuilder texto = new StringBuilder();
            texto.AppendLine("REPORTE DE BECARIOS");
            texto.AppendLine("===================");

            // Reflection: buscamos todas las propiedades de la clase Becario
            var propiedades = typeof(Becario).GetProperties();

            foreach (var becario in becarios)
            {
                foreach (var prop in propiedades)
                {
                    // Revisamos si esta propiedad tiene la etiqueta [ColumnaReporte]
                    var etiqueta = prop.GetCustomAttribute<ColumnaReporteAttribute>();

                    if (etiqueta != null)
                    {
                        var valor = prop.GetValue(becario);

                        // Si es dinero, usamos nuestro método de extensión (es-DO)
                        if (valor is decimal dinero)
                            texto.AppendLine($"{etiqueta.Encabezado}: {dinero.APesosDominicanos()}");
                        // Si es índice, usamos el otro método de extensión
                        else if (valor is double indice)
                            texto.AppendLine($"{etiqueta.Encabezado}: {indice.AFormatoIndice()}");
                        // Para todo lo demás (texto, estado), lo ponemos normal
                        else
                            texto.AppendLine($"{etiqueta.Encabezado}: {valor}");
                    }
                }

                texto.AppendLine("-------------------");
            }

            return texto.ToString();
        }
    }
}