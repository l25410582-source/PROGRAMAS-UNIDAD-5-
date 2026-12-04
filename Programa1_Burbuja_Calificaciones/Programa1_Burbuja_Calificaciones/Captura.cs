using System;

namespace Programa1_Burbuja_Calificaciones
{
    // Clase encargada de capturar o generar los datos
    static class Captura
    {
        public static void CapturarDatos(out string[] nombres, out double[] calificaciones)
        {
            int n = Validador.LeerEntero("¿Cuántos estudiantes? (1-50): ", 1, 50);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Generar calificaciones aleatorias");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            nombres = new string[n];
            calificaciones = new double[n];

            if (opcion == 1)
            {
                for (int i = 0; i < n; i++)
                {
                    nombres[i] = Validador.LeerTexto("Nombre del estudiante " + (i + 1) + ": ");
                    calificaciones[i] = Validador.LeerDecimal("Calificación de " + nombres[i] + " (0-100): ", 0, 100);
                }
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                {
                    nombres[i] = "Estudiante " + (i + 1);
                    calificaciones[i] = Math.Round(rnd.NextDouble() * 100, 1);
                }
            }
        }

        public static bool PedirOrden()
        {
            Console.WriteLine("\n1. Ascendente (menor a mayor)");
            Console.WriteLine("2. Descendente (mayor a menor)");
            return Validador.LeerEntero("Elija el orden: ", 1, 2) == 1;
        }
    }
}
