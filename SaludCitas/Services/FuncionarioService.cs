using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using SaludCitas.Data;
using SaludCitas.Models;
using SaludCitas.Services.Interfaces;

namespace SaludCitas.Services
{
    public class FuncionarioService(ApplicationDbContext context) : IFuncionarioService
    {
        public async Task<IEnumerable<Funcionario>> GetAllAsync()
        {
            return await context.Funcionarios.ToListAsync();
        }

        public async Task<Funcionario> GetByIdAsync(int id)
        {
            return await context.Funcionarios.FindAsync(id);
        }

        public async Task<Funcionario> CreateAsync(Funcionario funcionario)
        {
            context.Funcionarios.Add(funcionario);
            await context.SaveChangesAsync();
            return funcionario;
        }

        public async Task<bool> UpdateAsync(Funcionario funcionario)
        {
            var exists = await context.Funcionarios.AnyAsync(f => f.Id == funcionario.Id);
            if (!exists) return false;

            context.Funcionarios.Update(funcionario);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var funcionario = await context.Funcionarios.FindAsync(id);
            if (funcionario == null) return false;

            context.Funcionarios.Remove(funcionario);
            await context.SaveChangesAsync();
            return true;
        }
    }
}