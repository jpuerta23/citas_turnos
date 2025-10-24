using Microsoft.EntityFrameworkCore;
using SaludCitas.Data;
using SaludCitas.Models;
using SaludCitas.Services.Interfaces;

namespace SaludCitas.Services
{
    public class AfiliadoService(ApplicationDbContext context) : IAfiliadoService
    {
        public async Task<List<Afiliado>> ObtenerTodosAsync()
        {
            return await context.Afiliados
                .Where(a => a.Activo)
                .ToListAsync();
        }

        public async Task<Afiliado?> ObtenerPorIdAsync(int id)
        {
            return await context.Afiliados.FindAsync(id);
        }

        public async Task CrearAsync(Afiliado afiliado)
        {
            context.Afiliados.Add(afiliado);
            await context.SaveChangesAsync();
        }
        
    }
}