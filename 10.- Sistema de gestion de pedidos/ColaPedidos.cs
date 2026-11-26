using System;

namespace _10.__Sistema_de_gestion_de_pedidos
{
    public class ColaPedidos
    {
        private Nodo frente;
        private Nodo fin;

        private class Nodo
        {
            public Pedido Datos;
            public Nodo Siguiente;

            public Nodo(Pedido pedido)
            {
                Datos = pedido;
            }
        }

        public void Encolar(Pedido pedido)
        {
            Nodo nuevo = new Nodo(pedido);
            if (fin == null)
            {
                frente = fin = nuevo;
                return;
            }

            fin.Siguiente = nuevo;
            fin = nuevo;
        }

        public Pedido Desencolar()
        {
            if (frente == null)
                return null;

            Pedido pedido = frente.Datos;
            frente = frente.Siguiente;

            if (frente == null)
                fin = null;

            return pedido;
        }

        public Pedido CancelarPorNumero(int numero)
        {
            if (frente == null)
                return null;

            if (frente.Datos.Numero == numero)
            {
                return Desencolar();
            }

            Nodo actual = frente;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.Numero == numero)
                {
                    Pedido cancelado = actual.Siguiente.Datos;
                    if (actual.Siguiente == fin)
                        fin = actual;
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
                Console.WriteLine("No se encontraron pedidos normales para ese cliente.");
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
                Console.WriteLine("No hay pedidos normales pendientes.");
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