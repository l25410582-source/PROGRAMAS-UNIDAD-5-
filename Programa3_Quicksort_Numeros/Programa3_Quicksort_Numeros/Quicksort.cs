namespace Programa3_Quicksort_Numeros
{
    // Clase que implementa Quicksort y guarda sus estadísticas
    class Quicksort
    {
        public long Comparaciones { get; private set; }
        public long LlamadasRecursivas { get; private set; }

        public void Ordenar(int[] arr)
        {
            Comparaciones = 0;
            LlamadasRecursivas = 0;
            Ordenar(arr, 0, arr.Length - 1);
        }

        // Divide y vencerás:
        //   1. Se elige un pivote (el último elemento).
        //   2. Se PARTICIONA: menores a la izquierda, mayores a la derecha.
        //      El pivote queda en su posición final.
        //   3. Se aplica Quicksort recursivamente a cada mitad.
        private void Ordenar(int[] arr, int inicio, int fin)
        {
            LlamadasRecursivas++;

            if (inicio < fin)
            {
                int posPivote = Particionar(arr, inicio, fin);

                Ordenar(arr, inicio, posPivote - 1);   // Mitad izquierda
                Ordenar(arr, posPivote + 1, fin);      // Mitad derecha
            }
        }

        // Partición de Lomuto: devuelve la posición final del pivote
        private int Particionar(int[] arr, int inicio, int fin)
        {
            int pivote = arr[fin];
            int i = inicio - 1;   // Frontera de los elementos menores al pivote

            for (int j = inicio; j < fin; j++)
            {
                Comparaciones++;
                if (arr[j] <= pivote)
                {
                    i++;
                    Intercambiar(arr, i, j);
                }
            }

            Intercambiar(arr, i + 1, fin);   // Pivote a su posición definitiva
            return i + 1;
        }

        private void Intercambiar(int[] arr, int a, int b)
        {
            int temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
        }
    }
}
