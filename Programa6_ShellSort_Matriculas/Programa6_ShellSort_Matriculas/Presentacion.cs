using System;

namespace Programa6_ShellSort_Matriculas
{
    static class Presentacion
    {
        public static void MostrarArreglo(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("{0,10}", arr[i]);
                if ((i + 1) % 6 == 0)
                    Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
