namespace _10.__Sistema_de_gestion_de_pedidos
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Existencias { get; set; }
        public string Categoria { get; set; }

        public Producto(int id, string nombre, double precio, int existencias, string categoria)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
            Existencias = existencias;
            Categoria = categoria;
        }

        public override string ToString()
        {
            return $"ID: {Id} | {Nombre} ({Categoria}) | Precio: ${Precio:F2} | Stock: {Existencias}";
        }
    }
}