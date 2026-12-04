using System;

namespace Programa5_ShellSort_Tiempos
{
    // Clase que implementa ShellSort y guarda sus estadísticas.
    // ShellSort mejora la inserción comparando elementos separados por un
    // intervalo (gap). El gap empieza en n/2 y se reduce a la mitad hasta 1;
    // para entonces el arreglo ya está casi ordenado.
    class ShellSort
    {
        public long Comparaciones { get; private set; }
        public long Movimientos { get; private set; }

        public void Ordenar(double[] arr)
        {
            Comparaciones = 0;
            Movimientos = 0;
            int n = arr.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                Console.WriteLine("\nPasada con gap = " + gap);

                // Inserción con salto "gap"
                for (int i = gap; i < n; i++)
                {
                    double temp = arr[i];
                    int j = i;

                    // Se desplazan a la derecha los elementos mayores a temp
                    while (j >= gap)
                    {
                        Comparaciones++;
                        if (arr[j - gap] > temp)
                        {
                            arr[j] = arr[j - gap];
                            Movimientos++;
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    // Se coloca temp en su posición correcta
                    if (j != i)
                    {
                        arr[j] = temp;
                        Movimientos++;
                    }
                }

                Presentacion.MostrarArreglo(arr);
            }
        }
    }
}
