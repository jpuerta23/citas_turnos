namespace SaludCitas.Models
{
    public abstract class Persona
    {
        protected Persona() {} // Requerido por EF Core

        protected Persona(int id, string nombreCompleto, string documento, string telefono, string email)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Documento = documento;
            Telefono = telefono;
            Email = email;
        }

        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Documento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
    }
}