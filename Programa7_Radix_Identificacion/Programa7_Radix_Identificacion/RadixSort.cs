using System;
using System.Collections.Generic;

namespace Programa7_Radix_Identificacion
{
    // Radix Sort (LSD: del dígito menos significativo al más significativo).
    // NO compara números entre sí: los DISTRIBUYE en 10 "cubetas" (0-9)
    // según un dígito y luego los RECOGE en orden.
    //
    //   Pasada 1 -> dígito de las UNIDADES   (exp = 1)
    //   Pasada 2 -> dígito de las DECENAS    (exp = 10)
    //   Pasada 3 -> dígito de las CENTENAS   (exp = 100)
    //   ... hasta cubrir el dígito del número más grande.
    //
    // Las cubetas son colas (Queue) para conservar el orden entre números con
    // el mismo dígito (estabilidad), requisito para que el método funcione.
    class RadixSort
    {
        public void Ordenar(int[] arr)
        {
            int maximo = ObtenerMaximo(arr);
            long exp = 1;   // long para evitar desbordamiento
            int pasada = 1;

            while (maximo / exp > 0)
            {
                // Estructura auxiliar: 10 colas, una por cada dígito 0-9
                Queue<int>[] cubetas = new Queue<int>[10];
                for (int d = 0; d < 10; d++)
                    cubetas[d] = new Queue<int>();

                // FASE DE DISTRIBUCIÓN: cada número va a la cubeta de su dígito actual
                for (int i = 0; i < arr.Length; i++)
                {
                    int digito = (int)((arr[i] / exp) % 10);
                    cubetas[digito].Enqueue(arr[i]);
                }

                // FASE DE RECOLECCIÓN: se vacían las cubetas de la 0 a la 9
                int k = 0;
                for (int d = 0; d < 10; d++)
                {
                    while (cubetas[d].Count > 0)
                    {
                        arr[k] = cubetas[d].Dequeue();
                        k++;
                    }
                }

                Console.WriteLine("\nPasada {0} ({1}):", pasada, NombreDigito(exp));
                Presentacion.MostrarArreglo(arr);

                exp *= 10;
                pasada++;
            }
        }

        private int ObtenerMaximo(int[] arr)
        {
            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
            }
            return max;
        }

        private string NombreDigito(long exp)
        {
            switch (exp)
            {
                case 1: return "unidades";
                case 10: return "decenas";
                case 100: return "centenas";
                case 1000: return "millares";
                default: return "posición 10^" + (exp.ToString().Length - 1);
            }
        }
    }
}
