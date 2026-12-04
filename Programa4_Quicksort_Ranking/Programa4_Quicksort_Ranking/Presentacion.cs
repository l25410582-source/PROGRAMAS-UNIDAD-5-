using System;

namespace Programa4_Quicksort_Ranking
{
    static class Presentacion
    {
        public static void MostrarLista(Participante[] torneo)
        {
            for (int i = 0; i < torneo.Length; i++)
                Console.WriteLine("{0,3}. {1,-20} {2,8:F1} pts", i + 1, torneo[i].Nombre, torneo[i].Puntos);
        }

        // Si dos participantes tienen los mismos puntos, comparten posición.
        public static void MostrarRanking(Participante[] arr)
        {
            Console.WriteLine("\n--- RANKING (mayor a menor) ---");
            Console.WriteLine("{0,-6} {1,-20} {2,8}", "Pos.", "Participante", "Puntos");
            Console.WriteLine(new string('-', 38));

            int posicion = 1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0 && arr[i].Puntos != arr[i - 1].Puntos)
                    posicion = i + 1;

                Console.WriteLine("{0,-6} {1,-20} {2,8:F1}", posicion + "°", arr[i].Nombre, arr[i].Puntos);
            }
        }

        public static void MostrarEstadisticas(Quicksort q)
        {
            Console.WriteLine("\nComparaciones: " + q.Comparaciones);
            Console.WriteLine("Intercambios : " + q.Intercambios);
        }
    }
}
