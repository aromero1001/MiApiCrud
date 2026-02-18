namespace MiApiCrud
{
    public class Producto
    {
        public int Id { get; init; }

        public string Nombre {
            get => field;
            set => field = string.IsNullOrWhiteSpace(value) ? "Sin Nombre" : value;
        }

        public decimal Precio { get; set; }
    }
}
