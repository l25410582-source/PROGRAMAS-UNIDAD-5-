namespace Programa6_ShellSort_Matriculas
{
    // ShellSort: inserción con saltos (gap) decrecientes n/2, n/4, ..., 1.
    // Con gap = 1 equivale a inserción simple, pero el arreglo llega casi
    // ordenado gracias a las pasadas anteriores.
    class ShellSort
    {
        public void Ordenar(int[] arr)
        {
            int n = arr.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j = i;

                    // Desplazar elementos separados por "gap" que sean mayores a temp
                    while (j >= gap && arr[j - gap] > temp)
                    {
                        arr[j] = arr[j - gap];
                        j -= gap;
                    }

                    arr[j] = temp;
                }
            }
        }
    }
}
