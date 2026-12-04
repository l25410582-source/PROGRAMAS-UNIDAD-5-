using System;

namespace Programa6_ShellSort_Matriculas
{
    static class Captura
    {
        public const int MINIMO = 15;   // Mínimo de matrículas a capturar

        public static int[] CapturarMatriculas()
        {
            int n = Validador.LeerEntero("¿Cuántas matrículas desea capturar? (" + MINIMO + "-50): ", MINIMO, 50);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Generar matrículas aleatorias");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            int[] matriculas = new int[n];

            if (opcion == 1)
            {
                for (int i = 0; i < n; i++)
                    matriculas[i] = Validador.LeerEntero("Matrícula " + (i + 1) + " (entero positivo): ", 1, int.MaxValue);
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                    matriculas[i] = rnd.Next(20200000, 20260000);
            }

            return matriculas;
        }
    }
}
