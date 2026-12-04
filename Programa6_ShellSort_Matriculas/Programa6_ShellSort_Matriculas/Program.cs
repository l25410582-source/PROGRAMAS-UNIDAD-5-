using System;

namespace Programa6_ShellSort_Matriculas
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repetir = true;

            while (repetir)
            {
                Console.Clear();
                Console.WriteLine("=== PROGRAMA 6: MATRÍCULAS CON SHELLSORT ===\n");

                int[] matriculas = Captura.CapturarMatriculas();

                Console.WriteLine("\n--- Matrículas originales ---");
                Presentacion.MostrarArreglo(matriculas);

                new ShellSort().Ordenar(matriculas);

                Console.WriteLine("\n--- Matrículas ordenadas (ascendente) ---");
                Presentacion.MostrarArreglo(matriculas);

                Console.Write("\n¿Desea ordenar otra secuencia de datos? (s/n): ");
                repetir = Console.ReadLine().Trim().ToLower() == "s";
            }

            Console.WriteLine("\nFin del programa.");
        }
    }
}
