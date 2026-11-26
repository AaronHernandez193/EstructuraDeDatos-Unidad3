using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.__Reproductor_de_Musica
{
    internal class Program
    {
        static Listacircular playlist = new Listacircular();

        static void Main()
        {
            Listacircular reproductor = new Listacircular();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== REPRODUCTOR DE MÚSICA (LISTA CIRCULAR) ===");
                Console.WriteLine("1. Agregar canción a la lista");
                Console.WriteLine("2. Reproducir siguiente canción");
                Console.WriteLine("3. Mostrar lista de reproducción");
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
                        Console.Write("Nombre de la canción: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Artista: ");
                        string artista = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(nombre) && !string.IsNullOrWhiteSpace(artista))
                        {
                            Cancion nuevaCancion = new Cancion(nombre, artista);
                            reproductor.Agregar(nuevaCancion);
                            Console.WriteLine("\nCanción agregada a la cola.");
                        }
                        else
                        {
                            Console.WriteLine("\nEl nombre y el artista son obligatorios.");
                        }
                        break;

                    case 2:
                        reproductor.Siguiente();
                        break;

                    case 3:
                        Console.WriteLine("--- LISTA DE REPRODUCCIÓN ---");
                        reproductor.Mostrar();
                        break;

                    case 4:
                        Console.WriteLine("Cerrando reproductor...");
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
