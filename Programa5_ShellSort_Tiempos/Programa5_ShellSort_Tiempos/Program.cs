using System;

namespace Programa5_ShellSort_Tiempos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA 5: TIEMPOS DE EJECUCIÓN CON SHELLSORT ===\n");

            double[] tiempos = Captura.ObtenerTiempos();

            Console.WriteLine("\n--- Tiempos originales (ms) ---");
            Presentacion.MostrarArreglo(tiempos);

            ShellSort shell = new ShellSort();
            shell.Ordenar(tiempos);

            Console.WriteLine("\n--- Tiempos ordenados (ms) ---");
            Presentacion.MostrarArreglo(tiempos);
            Presentacion.MostrarEstadisticas(shell);
        }
    }
}
