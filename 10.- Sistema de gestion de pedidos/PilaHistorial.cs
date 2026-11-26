using System;

namespace _10.__Sistema_de_gestion_de_pedidos
{
    public class PilaHistorial
    {
        private Nodo tope;

        private class Nodo
        {
            public string Descripcion;
            public Nodo Siguiente;

            public Nodo(string descripcion)
            {
                Descripcion = descripcion;
            }
        }

        public void Push(string operacion)
        {
            string registro = $"[{DateTime.Now:HH:mm:ss}] {operacion}";
            Nodo nuevo = new Nodo(registro);
            nuevo.Siguiente = tope;
            tope = nuevo;
        }

        public void Mostrar()
        {
            if (tope == null)
            {
                Console.WriteLine("El historial de operaciones está vacío.");
                return;
            }

            Nodo actual = tope;
            while (actual != null)
            {
                Console.WriteLine(actual.Descripcion);
                actual = actual.Siguiente;
            }
        }
    }
}