namespace Programa8_Radix_Ventas
{
    // Registro de venta: el Folio es la clave de ordenamiento.
    // Al mover el objeto completo se conserva la asociación folio-registro.
    class Venta
    {
        public int Folio { get; set; }
        public string Descripcion { get; set; }
        public double Monto { get; set; }

        public Venta(int folio, string descripcion, double monto)
        {
            Folio = folio;
            Descripcion = descripcion;
            Monto = monto;
        }
    }
}
