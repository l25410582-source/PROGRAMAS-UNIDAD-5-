using System;

namespace Programa1_Burbuja_Calificaciones
{
    // Clase encargada de mostrar información en pantalla
    static class Presentacion
    {
        public static void MostrarLista(string[] nombres, double[] calif)
        {
            for (int i = 0; i < calif.Length; i++)
                Console.WriteLine("{0,3}. {1,-20} {2,6:F1}", i + 1, nombres[i], calif[i]);
        }

        public static void MostrarEstadisticas(Burbuja burbuja)
        {
            Console.WriteLine("\nComparaciones: " + burbuja.Comparaciones);
            Console.WriteLine("Intercambios : " + burbuja.Intercambios);
        }
    }
}
