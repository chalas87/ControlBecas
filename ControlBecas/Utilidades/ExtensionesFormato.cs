using System.Globalization;

namespace ControlBecas.Utilidades
{
    public static class ExtensionesFormato
    {
        private static readonly CultureInfo CulturaDO = new CultureInfo("es-DO");

        // Método de extensión 1: convierte cualquier decimal a formato moneda dominicana (RD$ 15,000.00)
        public static string APesosDominicanos(this decimal monto)
        {
            return monto.ToString("C2", CulturaDO);
        }

        // Método de extensión 2: formatea el índice académico siempre con 2 decimales (ej. 3.85)
        public static string AFormatoIndice(this double indice)
        {
            return indice.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}