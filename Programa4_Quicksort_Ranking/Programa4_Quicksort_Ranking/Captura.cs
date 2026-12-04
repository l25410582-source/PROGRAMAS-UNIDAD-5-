using System;

namespace Programa4_Quicksort_Ranking
{
    static class Captura
    {
        public static Participante[] CapturarParticipantes()
        {
            int n = Validador.LeerEntero("¿Cuántos participantes? (2-30): ", 2, 30);

            Console.WriteLine("\n1. Capturar manualmente");
            Console.WriteLine("2. Cargar participantes de ejemplo");
            int opcion = Validador.LeerEntero("Elija una opción: ", 1, 2);

            Participante[] lista = new Participante[n];

            if (opcion == 1)
            {
                for (int i = 0; i < n; i++)
                {
                    string nombre = Validador.LeerTexto("Nombre del participante " + (i + 1) + ": ");
                    double puntos = Validador.LeerDecimal("Puntuación de " + nombre + ": ", 0, 10000);
                    lista[i] = new Participante(nombre, puntos);
                }
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                    lista[i] = new Participante("Participante " + (i + 1), rnd.Next(0, 101));
            }

            return lista;
        }
    }
}
