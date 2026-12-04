using System;

namespace Programa7_Radix_Identificacion
{
    static class Presentacion
    {
        public static void MostrarArreglo(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("{0,10}", arr[i]);
                if ((i + 1) % 8 == 0)
                    Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
