using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.__Sistema_de_administracion_de_tareas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaDoble listaTareas = new ListaDoble();
            int contadorId = 1;
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE ADMINISTRACIÓN DE TAREAS ===");
                Console.WriteLine("1. Agregar nueva tarea");
                Console.WriteLine("2. Mostrar todas las tareas");
                Console.WriteLine("3. Buscar tarea por ID");
                Console.WriteLine("4. Marcar tarea como completada");
                Console.WriteLine("5. Salir");
                Console.Write("\nSelecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nPor favor, ingresa un número válido.");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa la descripción de la tarea: ");
                        string descripcion = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(descripcion))
                        {
                            Tarea nuevaTarea = new Tarea(contadorId++, descripcion);
                            listaTareas.Insertar(nuevaTarea);
                            Console.WriteLine("\nTarea agregada correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("\nLa descripción no puede estar vacía.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("--- LISTA DE TAREAS ---");
                        listaTareas.Mostrar();
                        break;

                    case 3:
                        Console.Write("Ingresa el ID de la tarea a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int idBuscar))
                        {
                            Tarea encontrada = listaTareas.Buscar(idBuscar);
                            if (encontrada != null)
                            {
                                Console.WriteLine($"\nTarea encontrada: {encontrada}");
                            }
                            else
                            {
                                Console.WriteLine("\nNo se encontró ninguna tarea con ese ID.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nID inválido.");
                        }
                        break;

                    case 4:
                        Console.Write("Ingresa el ID de la tarea a completar: ");
                        if (int.TryParse(Console.ReadLine(), out int idCompletar))
                        {
                            Tarea tareaCompletar = listaTareas.Buscar(idCompletar);
                            if (tareaCompletar != null)
                            {
                                tareaCompletar.Estado = "Completada";
                                Console.WriteLine("\nEstado actualizado a 'Completada'.");
                            }
                            else
                            {
                                Console.WriteLine("\nNo se encontró ninguna tarea con ese ID.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nID inválido.");
                        }
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }
    }
}
