using System;

namespace _10.__Sistema_de_gestion_de_pedidos
{
    public class ColaPrioridadPedidos
    {
        private Nodo frente;

        private class Nodo
        {
            public Pedido Datos;
            public Nodo Siguiente;

            public Nodo(Pedido pedido)
            {
                Datos = pedido;
            }
        }

        public void Insertar(Pedido pedido)
        {
            Nodo nuevo = new Nodo(pedido);
            if (frente == null || pedido.Prioridad < frente.Datos.Prioridad)
            {
                nuevo.Siguiente = frente;
                frente = nuevo;
                return;
            }

            Nodo actual = frente;
            while (actual.Siguiente != null && actual.Siguiente.Datos.Prioridad <= pedido.Prioridad)
            {
                actual = actual.Siguiente;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        public Pedido Atender()
        {
            if (frente == null)
                return null;

            Pedido pedido = frente.Datos;
            frente = frente.Siguiente;
            return pedido;
        }

        public Pedido CancelarPorNumero(int numero)
        {
            if (frente == null)
                return null;

            if (frente.Datos.Numero == numero)
            {
                return Atender();
            }

            Nodo actual = frente;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.Numero == numero)
                {
                    Pedido cancelado = actual.Siguiente.Datos;
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return cancelado;
                }
                actual = actual.Siguiente;
            }
            return null;
        }

        public void BuscarPorCliente(string cliente)
        {
            Nodo actual = frente;
            bool encontrado = false;

            while (actual != null)
            {
                if (actual.Datos.Cliente.IndexOf(cliente, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine(actual.Datos);
                    encontrado = true;
                }
                actual = actual.Siguiente;
            }

            if (!encontrado)
                Console.WriteLine("No se encontraron pedidos urgentes para ese cliente.");
        }

        public int Contar()
        {
            int count = 0;
            Nodo actual = frente;
            while (actual != null)
            {
                count++;
                actual = actual.Siguiente;
            }
            return count;
        }

        public void Mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay pedidos urgentes pendientes.");
                return;
            }

            Nodo actual = frente;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos);
                actual = actual.Siguiente;
            }
        }
    }
}