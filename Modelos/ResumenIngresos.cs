using System.Collections.Generic;

namespace ControlVisitantes.Modelos
{
    public class ResumenIngresos
    {
        // Cantidad de ingresos activos registrados.
        public int TotalIngresos { get; set; }

        // Cantidad total de personas que ingresaron.
        public int TotalPersonas { get; set; }

        // Monto total recaudado.
        public decimal MontoRecaudado { get; set; }

        // Lista con el resumen de visitantes por tipo.
        public List<ResumenTipoVisitante> VisitantesPorTipo { get; set; }
            = new List<ResumenTipoVisitante>();
    }
}
