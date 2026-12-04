using System;

namespace Programa3_Quicksort_Numeros
{
    // Clase encargada de capturar o generar los 20 números
    static class Captura
    {
        public const int TAMANO = 20;

        public static int[] ObtenerNumeros()
        {
            Console.WriteLine("1. Capturar los 20 números manualmente");
            Console.WriteLine("2. Generar 20 números aleatorios");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            int[] arr = new int[TAMANO];

            if (opcion == 1)
            {
                for (int i = 0; i < TAMANO; i++)
                    arr[i] = Validador.LeerEntero("Número " + (i + 1) + ": ", int.MinValue, int.MaxValue);
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < TAMANO; i++)
                    arr[i] = rnd.Next(1, 101);
            }

            return arr;
        }
    }
}
