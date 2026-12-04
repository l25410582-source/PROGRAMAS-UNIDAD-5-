using System;

namespace Programa8_Radix_Ventas
{
    static class Captura
    {
        public static Venta[] ObtenerVentas()
        {
            int n = Validador.LeerEntero("¿Cuántas ventas desea registrar? (2-30): ", 2, 30);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Generar ventas aleatorias");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            Venta[] ventas = new Venta[n];

            if (opcion == 1)
            {
                for (int i = 0; i < n; i++)
                {
                    int folio;
                    // El folio debe ser entero no negativo y no repetirse
                    while (true)
                    {
                        folio = Validador.LeerEntero("Folio de la venta " + (i + 1) + " (entero >= 0): ", 0, 999999999);
                        if (!FolioExiste(ventas, i, folio))
                            break;
                        Console.WriteLine("  Ese folio ya fue registrado.");
                    }

                    string descripcion = Validador.LeerTexto("Descripción: ");
                    double monto = Validador.LeerDecimal("Monto: ", 0.01, 10000000);
                    ventas[i] = new Venta(folio, descripcion, monto);
                }
            }
            else
            {
                Random rnd = new Random();
                string[] productos = { "Laptop", "Mouse", "Teclado", "Monitor", "Impresora",
                                       "Audífonos", "Webcam", "Router", "Tablet", "Bocinas" };

                for (int i = 0; i < n; i++)
                {
                    int folio;
                    do
                    {
                        folio = rnd.Next(1000, 99999);
                    } while (FolioExiste(ventas, i, folio));

                    string descripcion = "Venta de " + productos[rnd.Next(productos.Length)];
                    double monto = Math.Round(rnd.Next(100, 20000) + rnd.NextDouble(), 2);
                    ventas[i] = new Venta(folio, descripcion, monto);
                }
            }

            return ventas;
        }

        // Revisa si el folio ya está en las primeras "cantidad" posiciones
        private static bool FolioExiste(Venta[] ventas, int cantidad, int folio)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (ventas[i].Folio == folio)
                    return true;
            }
            return false;
        }
    }
}
