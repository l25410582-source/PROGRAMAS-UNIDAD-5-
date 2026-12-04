using System;

namespace Programa7_Radix_Identificacion
{
    static class Captura
    {
        public static int[] ObtenerNumeros()
        {
            int n = Validador.LeerEntero("¿Cuántos números desea ordenar? (2-30): ", 2, 30);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Generar números aleatorios");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            int[] arr = new int[n];

            if (opcion == 1)
            {
                // Radix Sort solo funciona con enteros NO negativos
                for (int i = 0; i < n; i++)
                    arr[i] = Validador.LeerEntero("Número " + (i + 1) + " (entero >= 0): ", 0, 999999999);
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                    arr[i] = rnd.Next(0, 100000);
            }

            return arr;
        }
    }
}
