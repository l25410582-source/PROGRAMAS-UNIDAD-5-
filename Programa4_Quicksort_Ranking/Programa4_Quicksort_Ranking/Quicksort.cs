namespace Programa4_Quicksort_Ranking
{
    // Quicksort adaptado a registros y a orden DESCENDENTE:
    // los que tienen MÁS puntos quedan a la izquierda del pivote.
    class Quicksort
    {
        public long Comparaciones { get; private set; }
        public long Intercambios { get; private set; }

        public void Ordenar(Participante[] arr)
        {
            Comparaciones = 0;
            Intercambios = 0;
            Ordenar(arr, 0, arr.Length - 1);
        }

        private void Ordenar(Participante[] arr, int inicio, int fin)
        {
            if (inicio < fin)
            {
                int posPivote = Particionar(arr, inicio, fin);

                Ordenar(arr, inicio, posPivote - 1);
                Ordenar(arr, posPivote + 1, fin);
            }
        }

        private int Particionar(Participante[] arr, int inicio, int fin)
        {
            double pivote = arr[fin].Puntos;
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                Comparaciones++;
                // Descendente: los mayores o iguales al pivote van a la izquierda
                if (arr[j].Puntos >= pivote)
                {
                    i++;
                    Intercambiar(arr, i, j);
                }
            }

            Intercambiar(arr, i + 1, fin);
            return i + 1;
        }

        private void Intercambiar(Participante[] arr, int a, int b)
        {
            if (a == b)
                return;   // Misma posición: no hay nada que mover

            Participante temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
            Intercambios++;
        }
    }
}
