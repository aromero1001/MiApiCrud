namespace MiApiCrud
{
    public interface IProductoService
    {
        IEnumerable<Producto> ObtenerTodos();
        Producto? ObtenerPorId(int id);

        void Agregar(Producto p);

        void Actualizar(Producto p);

        void Eliminar(int id);

    }
}
