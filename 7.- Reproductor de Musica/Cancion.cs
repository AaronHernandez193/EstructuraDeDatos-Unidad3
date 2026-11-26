using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.__Reproductor_de_Musica
{
    public class Cancion
    {
        public string Nombre { get; set; }
        public string Artista { get; set; }

        public Cancion(string nombre, string artista)
        {
            Nombre = nombre;
            Artista = artista;
        }

        public override string ToString()
        {
            return $"{Nombre} - {Artista} ";
        }
    }
}
