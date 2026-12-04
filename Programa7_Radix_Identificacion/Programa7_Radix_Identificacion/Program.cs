using System;

namespace Programa7_Radix_Identificacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA 7: RADIX SORT (NÚMEROS DE IDENTIFICACIÓN) ===\n");

            int[] numeros = Captura.ObtenerNumeros();

            Console.WriteLine("\n--- Números antes de ordenar ---");
            Presentacion.MostrarArreglo(numeros);

            new RadixSort().Ordenar(numeros);

            Console.WriteLine("\n--- Números después de ordenar ---");
            Presentacion.MostrarArreglo(numeros);
        }
    }
}
