using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9.Sistema_de_control_de_procesos_de_un_sistema_operativo
{
    public class ColaCircularListos
    {
        private Nodo ultimo; // Apuntar al último permite acceder al primero (ultimo.Siguiente) en O(1)

        private class Nodo
        {
            public Proceso Datos;
            public Nodo Siguiente;

            public Nodo(Proceso proceso)
            {
                Datos = proceso;
            }
        }

        public bool EstaVacia()
        {
            return ultimo == null;
        }

        public void Encolar(Proceso proceso)
        {
            Nodo nuevo = new Nodo(proceso);
            proceso.Estado = "LISTO";

            if (ultimo == null)
            {
                ultimo = nuevo;
                nuevo.Siguiente = nuevo;
            }
            else
            {
                nuevo.Siguiente = ultimo.Siguiente;
                ultimo.Siguiente = nuevo;
                ultimo = nuevo;
            }
        }

        public Proceso Desencolar()
        {
            if (ultimo == null)
                return null;

            Nodo primero = ultimo.Siguiente;
            Proceso datos = primero.Datos;

            if (primero == ultimo)
            {
                ultimo = null;
            }
            else
            {
                ultimo.Siguiente = primero.Siguiente;
            }

            return datos;
        }

        public void Rotar()
        {
            if (ultimo != null)
            {
                ultimo = ultimo.Siguiente;
            }
        }

        public bool EliminarPorPID(int pid)
        {
            if (ultimo == null)
                return false;

            Nodo actual = ultimo.Siguiente;
            Nodo anterior = ultimo;

            do
            {
                if (actual.Datos.PID == pid)
                {
                    if (actual == ultimo && actual.Siguiente == ultimo)
                    {
                        ultimo = null;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                        if (actual == ultimo)
                            ultimo = anterior;
                    }
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            } while (actual != ultimo.Siguiente);

            return false;
        }

        public void Mostrar()
        {
            if (ultimo == null)
            {
                Console.WriteLine("La cola de procesos LISTOS está vacía.");
                return;
            }

            Nodo actual = ultimo.Siguiente;
            do
            {
                Console.WriteLine(actual.Datos);
                actual = actual.Siguiente;
            } while (actual != ultimo.Siguiente);
        }
    }
}
