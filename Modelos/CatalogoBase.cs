namespace ControlVisitantes.Modelos
{
    public abstract class CatalogoBase
    {
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}