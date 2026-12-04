using System;

namespace Programa2_Burbuja_Inventario
{
    // Clase con las consultas sobre el inventario YA ordenado ascendentemente:
    //   - el más barato es la primera posición
    //   - el más caro es la última posición
    static class Consultas
    {
        public static Producto MasBarato(Producto[] inventario)
        {
            return inventario[0];
        }

        public static Producto MasCaro(Producto[] inventario)
        {
            return inventario[inventario.Length - 1];
        }

        public static void Menu(Producto[] inventario)
        {
            int opcion;
            do
            {
                Console.WriteLine("\n----- CONSULTAS -----");
                Console.WriteLine("1. Producto más caro");
                Console.WriteLine("2. Producto más barato");
                Console.WriteLine("3. Mostrar inventario ordenado");
                Console.WriteLine("0. Salir");
                opcion = Validador.LeerEntero("Elija una opción: ", 0, 3);

                switch (opcion)
                {
                    case 1:
                        Producto caro = MasCaro(inventario);
                        Console.WriteLine("Más caro: {0} - ${1:F2}", caro.Nombre, caro.Precio);
                        break;
                    case 2:
                        Producto barato = MasBarato(inventario);
                        Console.WriteLine("Más barato: {0} - ${1:F2}", barato.Nombre, barato.Precio);
                        break;
                    case 3:
                        Presentacion.MostrarInventario(inventario);
                        break;
                }
            } while (opcion != 0);
        }
    }
}
