namespace ControlBecas.Utilidades
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnaReporteAttribute : Attribute
    {
        public string Encabezado { get; }

        public ColumnaReporteAttribute(string encabezado)
        {
            Encabezado = encabezado;
        }
    }
}