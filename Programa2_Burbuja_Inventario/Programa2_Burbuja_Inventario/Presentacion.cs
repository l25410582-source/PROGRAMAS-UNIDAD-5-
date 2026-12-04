using System;

namespace Programa2_Burbuja_Inventario
{
    // Clase encargada de mostrar información en pantalla
    static class Presentacion
    {
        public static void MostrarInventario(Producto[] inventario)
        {
            for (int i = 0; i < inventario.Length; i++)
                Console.WriteLine("{0,3}. {1,-20} ${2,10:F2}", i + 1, inventario[i].Nombre, inventario[i].Precio);
        }
    }
}
