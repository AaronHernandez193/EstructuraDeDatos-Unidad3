using System;


namespace _9.Sistema_de_control_de_procesos_de_un_sistema_operativo
{

    internal class Program
    {
        static void Main(string[] args)
        {
            ListaProcesos tablaProcesos = new ListaProcesos();
            ColaCircularListos colaListos = new ColaCircularListos();
            ColaBloqueados colaBloqueados = new ColaBloqueados();

            Proceso procesoEnEjecucion = null;
            int contadorPid = 100;
            int quantum = 20; // Tiempo de CPU asignado por ciclo (ms)
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE CONTROL DE PROCESOS (SO) ===");
                Console.WriteLine($"CPU ACTUAL: {(procesoEnEjecucion != null ? procesoEnEjecucion.ToString() : "[INACTIVO]")}");
                Console.WriteLine("-------------------------------------------");
                Console.WriteLine("1. Crear proceso");
                Console.WriteLine("2. Ejecutar proceso (Ciclo de CPU)");
                Console.WriteLine("3. Bloquear proceso en ejecución");
                Console.WriteLine("4. Desbloquear proceso (E/S completada)");
                Console.WriteLine("5. Buscar proceso por PID");
                Console.WriteLine("6. Mostrar todos los procesos (Lista Enlazada)");
                Console.WriteLine("7. Administrar colas de procesos (Listos / Bloqueados)");
                Console.WriteLine("8. Eliminar proceso");
                Console.WriteLine("9. Salir");
                Console.Write("\nSelecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nIngresa un número válido.");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1: // Crear proceso (NUEVO -> LISTO)
                        Console.Write("Nombre del proceso (ej. chrome.exe): ");
                        string nombre = Console.ReadLine();

                        Console.Write("Prioridad (1 Alta - 3 Baja): ");
                        int.TryParse(Console.ReadLine(), out int prioridad);

                        Console.Write("Tiempo de ejecución requerido (ms): ");
                        int.TryParse(Console.ReadLine(), out int tiempo);

                        if (!string.IsNullOrWhiteSpace(nombre) && tiempo > 0)
                        {
                            Proceso nuevo = new Proceso(++contadorPid, nombre, prioridad > 0 ? prioridad : 2, tiempo);
                            Console.WriteLine($"\nProceso creado en estado: {nuevo.Estado}");

                            tablaProcesos.Insertar(nuevo);
                            colaListos.Encolar(nuevo); // Pasa automáticamente a LISTO
                            Console.WriteLine($"Proceso PID {nuevo.PID} admitido en la cola circular (LISTO).");
                        }
                        else
                        {
                            Console.WriteLine("\nDatos inválidos. El nombre es obligatorio y el tiempo debe ser mayor a 0.");
                        }
                        break;

                    case 2: // Ejecutar proceso (LISTO -> EJECUTANDO -> LISTO/TERMINADO)
                        if (procesoEnEjecucion == null)
                        {
                            procesoEnEjecucion = colaListos.Desencolar();
                        }

                        if (procesoEnEjecucion == null)
                        {
                            Console.WriteLine("No hay procesos listos para ejecutar.");
                            break;
                        }

                        procesoEnEjecucion.Estado = "EJECUTANDO";
                        Console.WriteLine($"Ejecutando {procesoEnEjecucion.Nombre} (PID: {procesoEnEjecucion.PID}) durante quantum de {quantum}ms...");

                        procesoEnEjecucion.TiempoEjecucion -= quantum;

                        if (procesoEnEjecucion.TiempoEjecucion <= 0)
                        {
                            procesoEnEjecucion.TiempoEjecucion = 0;
                            procesoEnEjecucion.Estado = "TERMINADO";
                            Console.WriteLine($"-> El proceso PID {procesoEnEjecucion.PID} ha TERMINADO su ejecución.");
                            procesoEnEjecucion = null;
                        }
                        else
                        {
                            Console.WriteLine($"-> Quantum agotado. Tiempo restante: {procesoEnEjecucion.TiempoEjecucion}ms. Regresa a cola LISTO.");
                            colaListos.Encolar(procesoEnEjecucion);
                            procesoEnEjecucion = null;
                        }
                        break;

                    case 3: // Bloquear proceso (EJECUTANDO -> BLOQUEADO)
                        if (procesoEnEjecucion != null)
                        {
                            Console.WriteLine($"Bloqueando proceso actual: {procesoEnEjecucion.Nombre} (PID: {procesoEnEjecucion.PID})...");
                            colaBloqueados.Encolar(procesoEnEjecucion);
                            procesoEnEjecucion = null;
                            Console.WriteLine("Proceso movido a la cola de BLOQUEADOS.");
                        }
                        else
                        {
                            Console.WriteLine("No hay ningún proceso en ejecución en el CPU para bloquear.");
                            Console.WriteLine("Tip: Ejecuta un proceso primero o selecciona uno de la cola de listos.");
                        }
                        break;

                    case 4: // Desbloquear proceso (BLOQUEADO -> LISTO)
                        Proceso desbloqueado = colaBloqueados.Desencolar();
                        if (desbloqueado != null)
                        {
                            colaListos.Encolar(desbloqueado);
                            Console.WriteLine($"Proceso PID {desbloqueado.PID} ({desbloqueado.Nombre}) desbloqueado y enviado a cola LISTO.");
                        }
                        else
                        {
                            Console.WriteLine("No hay procesos en la cola de bloqueados.");
                        }
                        break;

                    case 5: // Buscar proceso
                        Console.Write("Ingresa el PID a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int pidBuscar))
                        {
                            Proceso encontrado = tablaProcesos.Buscar(pidBuscar);
                            Console.WriteLine(encontrado != null
                                ? $"\nProceso encontrado:\n{encontrado}"
                                : "\nNo existe ningún proceso con ese PID.");
                        }
                        break;

                    case 6: // Mostrar todos los procesos
                        Console.WriteLine("--- TABLA GENERAL DE PROCESOS (LISTA ENLAZADA) ---");
                        tablaProcesos.Mostrar();
                        break;

                    case 7: // Administrar colas
                        Console.WriteLine("--- COLA CIRCULAR (PROCESOS LISTOS) ---");
                        colaListos.Mostrar();

                        Console.WriteLine("\n--- COLA SIMPLE (PROCESOS BLOQUEADOS) ---");
                        colaBloqueados.Mostrar();

                        Console.WriteLine("\nOpciones de administración:");
                        Console.WriteLine("1. Rotar turno en cola circular de listos");
                        Console.WriteLine("2. Cambiar quantum del CPU (Actual: " + quantum + "ms)");
                        Console.WriteLine("0. Volver al menú principal");
                        Console.Write("Elige una acción: ");

                        if (int.TryParse(Console.ReadLine(), out int subOpcion))
                        {
                            if (subOpcion == 1)
                            {
                                colaListos.Rotar();
                                Console.WriteLine("Cola circular rotada al siguiente proceso.");
                            }
                            else if (subOpcion == 2)
                            {
                                Console.Write("Nuevo valor de quantum (ms): ");
                                if (int.TryParse(Console.ReadLine(), out int nuevoQuantum) && nuevoQuantum > 0)
                                {
                                    quantum = nuevoQuantum;
                                    Console.WriteLine($"Quantum actualizado a {quantum}ms.");
                                }
                            }
                        }
                        break;

                    case 8: // Eliminar proceso
                        Console.Write("Ingresa el PID del proceso a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int pidEliminar))
                        {
                            if (procesoEnEjecucion != null && procesoEnEjecucion.PID == pidEliminar)
                            {
                                procesoEnEjecucion = null;
                            }

                            colaListos.EliminarPorPID(pidEliminar);
                            colaBloqueados.EliminarPorPID(pidEliminar);
                            bool eliminado = tablaProcesos.Eliminar(pidEliminar);

                            Console.WriteLine(eliminado
                                ? $"\nProceso PID {pidEliminar} eliminado completamente del sistema."
                                : "\nNo se encontró el PID especificado.");
                        }
                        break;

                    case 9:
                        Console.WriteLine("Apagando kernel del simulador...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 9)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 9);
        }
    }
}
