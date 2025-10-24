namespace SaludCitas.Models
{
    public class Funcionario : Persona
    {
        public Funcionario() {} // Requerido por EF Core

        public Funcionario(
            int id,
            string nombreCompleto,
            string documento,
            string telefono,
            string email,
            string usuario,
            string passwordHash,
            string rol
        ) : base(id, nombreCompleto, documento, telefono, email)
        {
            Usuario = usuario;
            PasswordHash = passwordHash;
            Rol = rol;
        }

        public string Usuario { get; set; }
        public string PasswordHash { get; set; }
        public string Rol { get; set; }
    }
}