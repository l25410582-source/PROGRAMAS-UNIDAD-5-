namespace Programa2_Burbuja_Inventario
{
    // Clase que implementa el algoritmo Burbuja sobre registros
    class Burbuja
    {
        // Se compara el Precio pero se intercambia el objeto Producto
        // completo (nombre + precio), así los datos asociados se mueven juntos.
        public void OrdenarPorPrecio(Producto[] arr)
        {
            int n = arr.Length;

            for (int pasada = 0; pasada < n - 1; pasada++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - pasada; j++)
                {
                    if (arr[j].Precio > arr[j + 1].Precio)
                    {
                        Producto temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        huboIntercambio = true;
                    }
                }

                if (!huboIntercambio)
                    break;
            }
        }
    }
}
