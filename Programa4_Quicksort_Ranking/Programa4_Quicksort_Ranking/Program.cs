using System;

namespace Programa4_Quicksort_Ranking
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA 4: RANKING DEPORTIVO (QUICKSORT) ===\n");

            Participante[] torneo = Captura.CapturarParticipantes();

            Console.WriteLine("\n--- Participantes (orden de captura) ---");
            Presentacion.MostrarLista(torneo);

            Quicksort quicksort = new Quicksort();
            quicksort.Ordenar(torneo);

            Presentacion.MostrarRanking(torneo);
            Presentacion.MostrarEstadisticas(quicksort);
        }
    }
}
