using System;
using System.Globalization;

namespace Programa1_Burbuja_Calificaciones
{
    // Clase encargada de leer y validar las entradas del usuario
    static class Validador
    {
        public static int LeerEntero(string mensaje, int min, int max)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                    return valor;
                Console.WriteLine("  Entrada inválida. Ingrese un entero entre {0} y {1}.", min, max);
            }
        }

        public static double LeerDecimal(string mensaje, double min, double max)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine().Replace(',', '.');
                if (double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out valor)
                    && valor >= min && valor <= max)
                    return valor;
                Console.WriteLine("  Entrada inválida. Ingrese un número entre {0} y {1}.", min, max);
            }
        }

        public static string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine().Trim();
                if (texto.Length > 0)
                    return texto;
                Console.WriteLine("  El texto no puede estar vacío.");
            }
        }
    }
}
