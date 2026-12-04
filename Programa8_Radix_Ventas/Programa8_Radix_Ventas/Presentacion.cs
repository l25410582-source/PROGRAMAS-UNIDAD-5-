using System;

namespace Programa8_Radix_Ventas
{
    static class Presentacion
    {
        public static void MostrarVentas(Venta[] ventas)
        {
            Console.WriteLine("{0,-10} {1,-28} {2,12}", "Folio", "Descripción", "Monto");
            Console.WriteLine(new string('-', 52));
            for (int i = 0; i < ventas.Length; i++)
                Console.WriteLine("{0,-10} {1,-28} {2,12:F2}", ventas[i].Folio, ventas[i].Descripcion, ventas[i].Monto);
        }

        public static void MostrarPasada(Venta[] arr, int pasada)
        {
            Console.WriteLine("\nPasada {0} (dígito en posición 10^{1}):", pasada, pasada - 1);
            for (int i = 0; i < arr.Length; i++)
                Console.Write(arr[i].Folio + "  ");
            Console.WriteLine();
        }
    }
}
