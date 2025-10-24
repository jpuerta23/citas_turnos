using SaludCitas.Models;

namespace SaludCitas.Services.Interfaces
{
    public interface IAfiliadoService
    {
        Task<List<Afiliado>> ObtenerTodosAsync();
        Task<Afiliado?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Afiliado afiliado);
    }
}