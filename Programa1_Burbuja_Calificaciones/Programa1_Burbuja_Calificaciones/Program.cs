using System;

namespace Programa1_Burbuja_Calificaciones
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repetir = true;

            while (repetir)
            {
                Console.Clear();
                Console.WriteLine("=== PROGRAMA 1: CALIFICACIONES CON BURBUJA ===\n");

                string[] nombres;
                double[] calificaciones;

                Captura.CapturarDatos(out nombres, out calificaciones);

                Console.WriteLine("\n--- Lista original ---");
                Presentacion.MostrarLista(nombres, calificaciones);

                bool ascendente = Captura.PedirOrden();

                Burbuja burbuja = new Burbuja();
                burbuja.Ordenar(nombres, calificaciones, ascendente);

                Console.WriteLine("\n--- Lista ordenada ({0}) ---",
                    ascendente ? "menor a mayor" : "mayor a menor");
                Presentacion.MostrarLista(nombres, calificaciones);
                Presentacion.MostrarEstadisticas(burbuja);

                Console.Write("\n¿Desea repetir el programa? (s/n): ");
                repetir = Console.ReadLine().Trim().ToLower() == "s";
            }
        }
    }
}
