namespace ControlVisitantes.Modelos
{
    public class ResumenTipoVisitante
    {
        // Nombre del tipo de visitante.
        public string TipoVisitante { get; set; } = string.Empty;

        // Cantidad de personas que ingresaron.
        public int CantidadPersonas { get; set; }

        // Dinero recaudado por este tipo de visitante.
        public decimal MontoRecaudado { get; set; }
    }
}
