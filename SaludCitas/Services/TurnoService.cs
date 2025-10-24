using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SaludCitas.Data;
using SaludCitas.Models;
using SaludCitas.Services.Interfaces;

namespace SaludCitas.Services
{
    public class TurnoService(ApplicationDbContext context) : ITurnoService
    {
        public async Task<Turno> GenerarTurnoAsync(string servicio, int? afiliadoId = null)
        {
            int ultimoNumero = await context.Turnos
                .Where(t => t.Servicio == servicio)
                .Select(t => t.Numero)
                .DefaultIfEmpty(0)
                .MaxAsync();

            var turno = new Turno
            {
                Numero = ultimoNumero + 1,
                Servicio = servicio,
                AfiliadoId = afiliadoId,
                Estado = "En espera"
            };

            context.Turnos.Add(turno);
            await context.SaveChangesAsync();
            return turno;
        }

        public async Task<Turno?> ObtenerTurnoActualAsync()
        {
            return await context.Turnos
                .Where(t => t.Estado == "Llamado" || t.Estado == "En atención")
                .OrderBy(t => t.FechaCreacion)
                .FirstOrDefaultAsync();
        }

        public async Task<Turno?> SiguienteTurnoAsync(int funcionarioId)
        {
            var turno = await context.Turnos
                .Where(t => t.Estado == "En espera")
                .OrderBy(t => t.FechaCreacion)
                .FirstOrDefaultAsync();

            if (turno != null)
            {
                turno.Estado = "Llamado";
                turno.FuncionarioId = funcionarioId;
                await context.SaveChangesAsync();
            }

            return turno;
        }

        public async Task<List<Turno>> ObtenerTurnosEnEsperaAsync()
        {
            return await context.Turnos
                .Where(t => t.Estado == "En espera")
                .OrderBy(t => t.FechaCreacion)
                .ToListAsync();
        }

        public async Task ReiniciarTurnosAsync()
        {
            context.Turnos.RemoveRange(context.Turnos);
            await context.SaveChangesAsync();
        }
    }
}
