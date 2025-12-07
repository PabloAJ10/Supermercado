namespace Supermercado.Models
{
    public class Producto
    {
        private int id;
        private string nombre;
        private int precio;
        private string marca;

        public Producto(int id, string nombre, int precio, string marca)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Precio = precio;
            this.Marca = marca;
        }

        public Producto()
        {
            this.Id = 0;
            this.Nombre = "";
            this.Precio = 0;
            this.Marca = "";
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int Precio { get => precio; set => precio = value; }
        public string Marca { get => marca; set => marca = value; }
    }
}
