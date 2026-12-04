namespace Programa2_Burbuja_Inventario
{
    // Registro que mantiene unidos el nombre y el precio.
    // Al intercambiar objetos completos nunca se pierde la correspondencia.
    class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public Producto(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
        }
    }
}
