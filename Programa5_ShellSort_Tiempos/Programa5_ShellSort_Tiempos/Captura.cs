using System;

namespace Programa5_ShellSort_Tiempos
{
    static class Captura
    {
        public static double[] ObtenerTiempos()
        {
            int n = Validador.LeerEntero("¿Cuántos tiempos desea ordenar? (2-50): ", 2, 50);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Generar tiempos aleatorios");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            double[] tiempos = new double[n];

            if (opcion == 1)
            {
                for (int i = 0; i < n; i++)
                    tiempos[i] = Validador.LeerDecimal("Tiempo " + (i + 1) + " en ms: ", 0, 1000000);
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                    tiempos[i] = Math.Round(10 + rnd.NextDouble() * 490, 2);   // 10 a 500 ms
            }

            return tiempos;
        }
    }
}
