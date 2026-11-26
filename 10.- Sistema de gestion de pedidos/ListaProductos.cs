using System;

namespace _10.__Sistema_de_gestion_de_pedidos
{
    public class ListaProductos
    {
        private Nodo inicio;

        private class Nodo
        {
            public Producto Datos;
            public Nodo Siguiente;

            public Nodo(Producto producto)
            {
                Datos = producto;
            }
        }

        public void Insertar(Producto producto)
        {
            Nodo nuevo = new Nodo(producto);
            if (inicio == null)
            {
                inicio = nuevo;
                return;
            }

            Nodo actual = inicio;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }

        public Producto Buscar(int id)
        {
            Nodo actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.Id == id)
                    return actual.Datos;
                actual = actual.Siguiente;
            }
            return null;
        }

        public bool Eliminar(int id)
        {
            if (inicio == null)
                return false;

            if (inicio.Datos.Id == id)
            {
                inicio = inicio.Siguiente;
                return true;
            }

            Nodo actual = inicio;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.Id == id)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public void Mostrar()
        {
            if (inicio == null)
            {
                Console.WriteLine("No hay productos registrados.");
                return;
            }

            Nodo actual = inicio;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos);
                actual = actual.Siguiente;
            }
        }

        public string ObtenerResumenProductos()
        {
            if (inicio == null) return "Sin productos";

            string resumen = "";
            Nodo actual = inicio;
            while (actual != null)
            {
                resumen += $"{actual.Datos.Nombre} (x{actual.Datos.Existencias})";
                if (actual.Siguiente != null) resumen += ", ";
                actual = actual.Siguiente;
            }
            return resumen;
        }

        // Restaura stock al inventario cuando se cancela un pedido
        public void DevolverStock(ListaProductos inventario)
        {
            Nodo actual = inicio;
            while (actual != null)
            {
                Producto prodInventario = inventario.Buscar(actual.Datos.Id);
                if (prodInventario != null)
                {
                    prodInventario.Existencias += actual.Datos.Existencias;
                }
                actual = actual.Siguiente;
            }
        }

        public int ContarProductos()
        {
            int contador = 0;
            Nodo actual = inicio;
            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }
            return contador;
        }
    }
}