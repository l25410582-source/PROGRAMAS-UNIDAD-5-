using System;

namespace Programa3_Quicksort_Numeros
{
    static class Presentacion
    {
        public static void MostrarArreglo(int[] arr)
        {
            Console.WriteLine(string.Join(", ", arr));
        }

        public static void MostrarEstadisticas(Quicksort q)
        {
            Console.WriteLine("\nComparaciones       : " + q.Comparaciones);
            Console.WriteLine("Llamadas recursivas : " + q.LlamadasRecursivas);
        }
    }
}
