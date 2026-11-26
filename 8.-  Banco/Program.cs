using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8.___Banco
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ColaPrioridad colaBanco = new ColaPrioridad();
            int contadorTurnos = 1;
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE TURNOS BANCARIOS (COLA DE PRIORIDAD) ===");
                Console.WriteLine("1. Registrar nuevo cliente");
                Console.WriteLine("2. Atender siguiente cliente");
                Console.WriteLine("3. Mostrar cola de espera");
                Console.WriteLine("4. Salir");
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
                        Console.Write("Nombre del cliente: ");
                        string nombre = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(nombre))
                        {
                            Console.WriteLine("\nEl nombre no puede estar vacío.");
                            break;
                        }

                        Console.WriteLine("\nNiveles de prioridad (menor número = mayor urgencia):");
                        Console.WriteLine("1 - Preferente (Adulto mayor / Embarazada / Discapacidad)");
                        Console.WriteLine("2 - Cliente VIP / Empresarial");
                        Console.WriteLine("3 - Cliente General");
                        Console.Write("Selecciona la prioridad (1-3): ");

                        if (int.TryParse(Console.ReadLine(), out int prioridad) && prioridad >= 1 && prioridad <= 3)
                        {
                            Cliente nuevoCliente = new Cliente(contadorTurnos++, nombre, prioridad);
                            colaBanco.Insertar(nuevoCliente);
                            Console.WriteLine($"\nCliente registrado: {nuevoCliente}");
                        }
                        else
                        {
                            Console.WriteLine("\nPrioridad inválida. Debe ser un número entre 1 y 3.");
                        }
                        break;

                    case 2:
                        Cliente atendido = colaBanco.Atender();
                        if (atendido != null)
                        {
                            Console.WriteLine($"Atendiendo a -> {atendido}");
                        }
                        else
                        {
                            Console.WriteLine("No hay clientes en espera.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("--- CLIENTES EN ESPERA ---");
                        colaBanco.Mostrar();
                        break;

                    case 4:
                        Console.WriteLine("Cerrando sistema del banco...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }
    }
}
