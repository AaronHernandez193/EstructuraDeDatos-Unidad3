using System;


namespace _9.Sistema_de_control_de_procesos_de_un_sistema_operativo
{
    public class ListaProcesos
    {
        private Nodo inicio;

        private class Nodo
        {
            public Proceso Datos;
            public Nodo Siguiente;

            public Nodo(Proceso proceso)
            {
                Datos = proceso;
            }
        }

        public void Insertar(Proceso proceso)
        {
            Nodo nuevo = new Nodo(proceso);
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

        public Proceso Buscar(int pid)
        {
            Nodo actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.PID == pid)
                    return actual.Datos;
                actual = actual.Siguiente;
            }
            return null;
        }

        public bool Eliminar(int pid)
        {
            if (inicio == null)
                return false;

            if (inicio.Datos.PID == pid)
            {
                inicio = inicio.Siguiente;
                return true;
            }

            Nodo actual = inicio;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.PID == pid)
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
                Console.WriteLine("No hay procesos registrados en el sistema.");
                return;
            }

            Nodo actual = inicio;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos);
                actual = actual.Siguiente;
            }
        }
    }
}
