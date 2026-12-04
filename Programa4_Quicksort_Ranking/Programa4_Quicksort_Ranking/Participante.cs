namespace Programa4_Quicksort_Ranking
{
    // Registro de un participante del torneo
    class Participante
    {
        public string Nombre { get; set; }
        public double Puntos { get; set; }

        public Participante(string nombre, double puntos)
        {
            Nombre = nombre;
            Puntos = puntos;
        }
    }
}
