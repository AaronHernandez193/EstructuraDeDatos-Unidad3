using System;


namespace _9.Sistema_de_control_de_procesos_de_un_sistema_operativo
{
    public class ColaBloqueados
    {
        private Nodo frente;
        private Nodo fin;

        private class Nodo
        {
            public Proceso Datos;
            public Nodo Siguiente;

            public Nodo(Proceso proceso)
            {
                Datos = proceso;
            }
        }

        public void Encolar(Proceso proceso)
        {
            Nodo nuevo = new Nodo(proceso);
            proceso.Estado = "BLOQUEADO";

            if (fin == null)
            {
                frente = fin = nuevo;
                return;
            }

            fin.Siguiente = nuevo;
            fin = nuevo;
        }

        public Proceso Desencolar()
        {
            if (frente == null)
                return null;

            Proceso datos = frente.Datos;
            frente = frente.Siguiente;

            if (frente == null)
                fin = null;

            return datos;
        }

        public bool EliminarPorPID(int pid)
        {
            if (frente == null)
                return false;

            if (frente.Datos.PID == pid)
            {
                Desencolar();
                return true;
            }

            Nodo actual = frente;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.PID == pid)
                {
                    if (actual.Siguiente == fin)
                        fin = actual;
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public void Mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay procesos BLOQUEADOS.");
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
