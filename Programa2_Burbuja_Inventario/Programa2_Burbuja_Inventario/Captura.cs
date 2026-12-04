using System;

namespace Programa2_Burbuja_Inventario
{
    // Clase encargada de capturar o generar el inventario
    static class Captura
    {
        public static Producto[] CapturarInventario()
        {
            int n = Validador.LeerEntero("¿Cuántos productos desea registrar? (mínimo 10, máximo 50): ", 10, 50);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Cargar productos de ejemplo");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            Producto[] inventario = new Producto[n];

            if (opcion == 1)
            {
                for (int i = 0; i < n; i++)
                {
                    string nombre = Validador.LeerTexto("Nombre del producto " + (i + 1) + ": ");
                    double precio = Validador.LeerDecimal("Precio de " + nombre + ": ", 0.01, 1000000);
                    inventario[i] = new Producto(nombre, precio);
                }
            }
            else
            {
                string[] nombres = { "Mouse", "Teclado", "Monitor", "Laptop", "Memoria USB",
                                     "Audífonos", "Webcam", "Impresora", "Router", "Disco duro",
                                     "Bocinas", "Micrófono", "Tablet", "Cargador", "Cable HDMI" };
                Random rnd = new Random();

                for (int i = 0; i < n; i++)
                {
                    string nombre = (i < nombres.Length) ? nombres[i] : "Producto " + (i + 1);
                    double precio = Math.Round(rnd.Next(50, 20000) + rnd.NextDouble(), 2);
                    inventario[i] = new Producto(nombre, precio);
                }
            }

            return inventario;
        }
    }
}
