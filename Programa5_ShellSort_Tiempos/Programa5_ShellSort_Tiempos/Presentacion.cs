using System;

namespace Programa5_ShellSort_Tiempos
{
    static class Presentacion
    {
        public static void MostrarArreglo(double[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("{0,8:F2}", arr[i]);
                if ((i + 1) % 8 == 0)
                    Console.WriteLine();
            }
            Console.WriteLine();
        }

        public static void MostrarEstadisticas(ShellSort shell)
        {
            Console.WriteLine("\nComparaciones: " + shell.Comparaciones);
            Console.WriteLine("Movimientos  : " + shell.Movimientos);
        }
    }
}
