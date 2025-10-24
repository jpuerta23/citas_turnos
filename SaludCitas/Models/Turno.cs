using System;

namespace SaludCitas.Models
{
    public class Turno
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Servicio { get; set; }
        public string Estado { get; set; } = "En espera";
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public int? AfiliadoId { get; set; }
        public Afiliado Afiliado { get; set; }

        public int? FuncionarioId { get; set; }
        public Funcionario Funcionario { get; set; }
    }
}