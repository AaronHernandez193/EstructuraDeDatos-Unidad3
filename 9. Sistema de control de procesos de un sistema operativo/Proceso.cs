

namespace _9.Sistema_de_control_de_procesos_de_un_sistema_operativo
{
    public class Proceso
    {
        public int PID { get; set; }
        public string Nombre { get; set; }
        public int Prioridad { get; set; }
        public string Estado { get; set; } // NUEVO, LISTO, EJECUTANDO, BLOQUEADO, TERMINADO
        public int TiempoEjecucion { get; set; } // En milisegundos o ciclos de CPU

        public Proceso(int pid, string nombre, int prioridad, int tiempoEjecucion)
        {
            PID = pid;
            Nombre = nombre;
            Prioridad = prioridad;
            TiempoEjecucion = tiempoEjecucion;
            Estado = "NUEVO";
        }

        public override string ToString()
        {
            return $"PID: {PID} | {Nombre} | Prioridad: {Prioridad} | Tiempo restante: {TiempoEjecucion}ms | Estado: [{Estado}]";
        }
    }
}
