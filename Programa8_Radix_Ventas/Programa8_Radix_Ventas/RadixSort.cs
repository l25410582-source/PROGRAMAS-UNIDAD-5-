using System;
using System.Collections.Generic;

namespace Programa8_Radix_Ventas
{
    // Radix Sort LSD sobre registros: se toma el dígito del FOLIO
    // (unidades, decenas, centenas...) para elegir la cubeta, pero lo que se
    // encola es la Venta completa, así el registro viaja con su clave.
    class RadixSort
    {
        public void Ordenar(Venta[] arr)
        {
            int maximo = ObtenerMaximoFolio(arr);
            long exp = 1;   // 1 = unidades, 10 = decenas, 100 = centenas...
            int pasada = 1;

            while (maximo / exp > 0)
            {
                // Estructura auxiliar: 10 colas (una por dígito 0-9)
                Queue<Venta>[] cubetas = new Queue<Venta>[10];
                for (int d = 0; d < 10; d++)
                    cubetas[d] = new Queue<Venta>();

                // DISTRIBUCIÓN
                for (int i = 0; i < arr.Length; i++)
                {
                    int digito = (int)((arr[i].Folio / exp) % 10);
                    cubetas[digito].Enqueue(arr[i]);
                }

                // RECOLECCIÓN (de la cubeta 0 a la 9)
                int k = 0;
                for (int d = 0; d < 10; d++)
                {
                    while (cubetas[d].Count > 0)
                    {
                        arr[k] = cubetas[d].Dequeue();
                        k++;
                    }
                }

                Presentacion.MostrarPasada(arr, pasada);

                exp *= 10;
                pasada++;
            }
        }

        private int ObtenerMaximoFolio(Venta[] arr)
        {
            int max = arr[0].Folio;
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i].Folio > max)
                    max = arr[i].Folio;
            }
            return max;
        }
    }
}
