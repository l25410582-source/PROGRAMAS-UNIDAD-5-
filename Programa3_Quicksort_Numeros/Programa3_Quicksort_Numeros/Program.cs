using System;

namespace Programa3_Quicksort_Numeros
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA 3: QUICKSORT CON 20 NÚMEROS ENTEROS ===\n");

            int[] numeros = Captura.ObtenerNumeros();

            Console.WriteLine("\n--- Datos antes de ordenar ---");
            Presentacion.MostrarArreglo(numeros);

            Quicksort quicksort = new Quicksort();
            quicksort.Ordenar(numeros);

            Console.WriteLine("\n--- Datos después de ordenar ---");
            Presentacion.MostrarArreglo(numeros);
            Presentacion.MostrarEstadisticas(quicksort);
        }
    }
}
