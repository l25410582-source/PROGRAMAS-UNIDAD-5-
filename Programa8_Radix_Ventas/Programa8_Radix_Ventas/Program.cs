using System;

namespace Programa8_Radix_Ventas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA 8: RADIX SORT (VENTAS POR FOLIO) ===\n");

            Venta[] ventas = Captura.ObtenerVentas();

            Console.WriteLine("\n--- Ventas en orden de captura ---");
            Presentacion.MostrarVentas(ventas);

            new RadixSort().Ordenar(ventas);

            Console.WriteLine("\n--- Ventas ordenadas por folio ---");
            Presentacion.MostrarVentas(ventas);

            Console.WriteLine("\nNota: Radix Sort requiere claves numéricas NO negativas;");
            Console.WriteLine("con folios negativos o con letras habría que adaptar el algoritmo.");
        }
    }
}
