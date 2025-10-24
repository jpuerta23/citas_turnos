using System.Collections.Generic;
using System.Threading.Tasks;
using SaludCitas.Models;

namespace SaludCitas.Services.Interfaces
{
    public interface ITurnoService
    {
        Task<Turno> GenerarTurnoAsync(string servicio, int? afiliadoId = null);
        Task<Turno> ObtenerTurnoActualAsync();
        Task<Turno> SiguienteTurnoAsync(int funcionarioId);
        Task<List<Turno>> ObtenerTurnosEnEsperaAsync();
        Task ReiniciarTurnosAsync();
    }
}