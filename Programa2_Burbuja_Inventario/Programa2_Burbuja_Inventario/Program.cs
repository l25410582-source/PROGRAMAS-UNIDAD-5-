using System;

namespace Programa2_Burbuja_Inventario
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA 2: INVENTARIO ORDENADO POR PRECIO (BURBUJA) ===\n");

            Producto[] inventario = Captura.CapturarInventario();

            Console.WriteLine("\n--- Inventario original ---");
            Presentacion.MostrarInventario(inventario);

            new Burbuja().OrdenarPorPrecio(inventario);

            Console.WriteLine("\n--- Inventario ordenado por precio (ascendente) ---");
            Presentacion.MostrarInventario(inventario);

            Consultas.Menu(inventario);
        }
    }
}
