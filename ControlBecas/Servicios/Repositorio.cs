using System.Collections;

namespace ControlBecas.Servicios
{
    public class Repositorio<T> : IEnumerable<T>
    {
        private readonly List<T> _elementos = new List<T>();

        public int Cantidad => _elementos.Count;

        public void Agregar(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "No se puede agregar un elemento vacío.");

            _elementos.Add(item);
        }

        public List<T> ObtenerTodos()
        {
            return new List<T>(_elementos);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _elementos.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}