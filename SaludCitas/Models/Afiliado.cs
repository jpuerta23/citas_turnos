namespace SaludCitas.Models
{
    public class Afiliado : Persona
    {
        public Afiliado() {} // Constructor requerido por EF Core

        public Afiliado(
            int id,
            string nombreCompleto,
            string documento,
            string telefono,
            string email,
            string codigoCarnet,
            string fotoUrl
        ) : base(id, nombreCompleto, documento, telefono, email)
        {
            CodigoCarnet = codigoCarnet;
            FotoUrl = fotoUrl;
        }

        public string CodigoCarnet { get; set; }
        public string FotoUrl { get; set; }
        public bool Activo { get; set; } = true;
    }
}