using System;

namespace _10.__Sistema_de_gestion_de_pedidos
{
    public class Pedido
    {
        public int Numero { get; set; }
        public string Cliente { get; set; }
        public DateTime Fecha { get; set; }
        public ListaProductos Productos { get; set; }
        public double Total { get; set; }
        public int Prioridad { get; set; } // 1 = Urgente Alta, 2 = Urgente Media, 3 = Normal
        public string Estado { get; set; } // Pendiente, Procesado, Cancelado

        public Pedido(int numero, string cliente, int prioridad)
        {
            Numero = numero;
            Cliente = cliente;
            Fecha = DateTime.Now;
            Productos = new ListaProductos();
            Total = 0;
            Prioridad = prioridad;
            Estado = "Pendiente";
        }

        public void AgregarProducto(Producto productoInventario, int cantidad)
        {
            // Se guarda una copia con la cantidad comprada en la propiedad Existencias
            Producto itemPedido = new Producto(
                productoInventario.Id,
                productoInventario.Nombre,
                productoInventario.Precio,
                cantidad,
                productoInventario.Categoria
            );

            Productos.Insertar(itemPedido);
            Total += productoInventario.Precio * cantidad;
            productoInventario.Existencias -= cantidad;
        }

        public override string ToString()
        {
            string tipo = Prioridad < 3 ? $"URGENTE (P{Prioridad})" : "Normal";
            return $"Pedido #{Numero} | Cliente: {Cliente} | Fecha: {Fecha:dd/MM/yyyy HH:mm} | Tipo: {tipo} | Total: ${Total:F2} | Estado: [{Estado}]\n   -> Artículos: {Productos.ObtenerResumenProductos()}";
        }
    }
}