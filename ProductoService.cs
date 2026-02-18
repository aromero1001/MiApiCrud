namespace MiApiCrud
{
    public class ProductoService : IProductoService
    {
        private List<Producto> _productors = [
            new Producto { Id = 1, Nombre = "Laptop", Precio = 1200 }
        ];

        public IEnumerable<Producto> ObtenerTodos() => _productors;

        public Producto ObtenerPorId(int id) => _productors.FirstOrDefault(x => x.Id == id);

        public void Agregar(Producto p) => _productors.Add(p);

        public void Actualizar(Producto p)
        {
            var index = _productors.FindIndex(x => x.Id == p.Id);

            if (index != -1)
                _productors[index] = p;
        }

        public void Eliminar(int id)
        {
            var index = _productors.FindIndex(x => x.Id == id);
            if (index != -1)
                _productors.RemoveAt(index);
        }
    }
}
