namespace PracticaProgramada01DAL.Entidades
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;

        // Colección en memoria
        public List<Telefono> Telefonos { get; set; } = new();
        public List<Correo> Correos { get; set; } = new();
    }
}
