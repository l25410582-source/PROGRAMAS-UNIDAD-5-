namespace Programa1_Burbuja_Calificaciones
{
    // Clase que implementa el algoritmo Burbuja y guarda sus estadísticas
    class Burbuja
    {
        public long Comparaciones { get; private set; }
        public long Intercambios { get; private set; }

        // Compara pares de elementos vecinos y los intercambia si están en
        // el orden incorrecto. En cada pasada el mayor (o menor) "sube" a su
        // posición final. Los nombres se intercambian junto con las
        // calificaciones para no perder la correspondencia.
        public void Ordenar(string[] nombres, double[] calif, bool ascendente)
        {
            Comparaciones = 0;
            Intercambios = 0;
            int n = calif.Length;

            for (int pasada = 0; pasada < n - 1; pasada++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - pasada; j++)
                {
                    Comparaciones++;

                    bool fueraDeOrden = ascendente
                        ? calif[j] > calif[j + 1]
                        : calif[j] < calif[j + 1];

                    if (fueraDeOrden)
                    {
                        double tempC = calif[j];
                        calif[j] = calif[j + 1];
                        calif[j + 1] = tempC;

                        string tempN = nombres[j];
                        nombres[j] = nombres[j + 1];
                        nombres[j + 1] = tempN;

                        Intercambios++;
                        huboIntercambio = true;
                    }
                }

                // Si una pasada completa no hizo intercambios, ya está ordenado
                if (!huboIntercambio)
                    break;
            }
        }
    }
}
